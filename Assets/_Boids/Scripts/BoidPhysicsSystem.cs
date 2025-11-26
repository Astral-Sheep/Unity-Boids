using System.ComponentModel;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;

namespace Boids
{
	public partial struct BoidPhysicsSystem : ISystem
	{
		private struct DirectionData
		{
			public float3 positionSum;
			public float weight;
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState pState)
		{
			float lDeltaTime = SystemAPI.Time.DeltaTime;

			foreach (var (lTransform, lBoid) in SystemAPI.Query<RefRW<LocalTransform>, RefRW<BoidComponent>>())
			{
				DirectionData lAttractionDirection = new DirectionData();
				DirectionData lAlignmentDirection = new DirectionData();
				DirectionData lRepulsionDirection = new DirectionData();
				bool lAlone = true;

				foreach (var (lOtherTransform, lOtherBoid) in SystemAPI.Query<RefRO<LocalTransform>, RefRO<BoidComponent>>())
				{
					if (lTransform.ValueRO.Equals(lOtherTransform.ValueRO))
						continue;

					float3 lOffset = lOtherTransform.ValueRO.Position - lTransform.ValueRO.Position;
					float lDistanceSqr = lOffset.x * lOffset.x + lOffset.y * lOffset.y + lOffset.z * lOffset.z;

					lAlone = false;
					float lRepulsionWeight = GetDistanceWeight(
						lDistanceSqr,
						lBoid.ValueRO.minRepulsionDistanceSqr,
						lBoid.ValueRO.maxRepulsionDistanceSqr
					);
					float lAlignmentWeight = GetDistanceWeight(
						lDistanceSqr,
						lBoid.ValueRO.minAlignmentDistanceSqr,
						lBoid.ValueRO.maxAlignmentDistanceSqr
					);
					float lAttractionWeight = GetDistanceWeight(
						lDistanceSqr,
						lBoid.ValueRO.minAttractionDistanceSqr,
						lBoid.ValueRO.maxAttractionDistanceSqr
					);

					lRepulsionDirection.weight += lRepulsionWeight;
					lAlignmentDirection.weight += lAlignmentWeight;
					lAttractionDirection.weight += lAttractionWeight;

					lRepulsionDirection.positionSum += lRepulsionWeight * lOtherTransform.ValueRO.Position;
					lAlignmentDirection.positionSum += lAlignmentWeight * lOtherBoid.ValueRO.direction;
					lAttractionDirection.positionSum += lAttractionWeight * lOtherTransform.ValueRO.Position;
				}

				if (!lAlone)
				{
					lBoid.ValueRW.direction = math.normalize(
						lBoid.ValueRO.direction * 5f
						+ math.min(lRepulsionDirection.weight, 1) * 3f * GetRepulsionDirection(lTransform.ValueRO, lRepulsionDirection)
						+ math.min(lAlignmentDirection.weight, 1) * 1f * GetAlignmentDirection(lAlignmentDirection)
						+ math.min(lAttractionDirection.weight, 1) * 3f * GetAttractionDirection(lTransform.ValueRO, lAttractionDirection)
					);

					lTransform.ValueRW.Rotation = quaternion.LookRotation(lBoid.ValueRO.direction, math.up());
				}

				lTransform.ValueRW.Position += lBoid.ValueRO.direction * lBoid.ValueRO.speed * lDeltaTime;
			}
		}

		[BurstCompile]
		private float3 GetAttractionDirection(in LocalTransform pTransform, DirectionData pData)
		{
			return math.abs(pData.weight) < math.EPSILON
				? float3.zero
				: math.normalize(pData.positionSum / pData.weight - pTransform.Position);
		}

		[BurstCompile]
		private float3 GetAlignmentDirection(DirectionData pData)
		{
			return math.abs(pData.weight) < math.EPSILON
				? float3.zero
				: math.normalize(pData.positionSum);
		}

		[BurstCompile]
		private float3 GetRepulsionDirection(in LocalTransform pTransform, DirectionData pData)
		{
			return math.abs(pData.weight) < math.EPSILON
				? float3.zero
				: -math.normalize(pData.positionSum / pData.weight - pTransform.Position);
		}

		[BurstCompile]
		private float GetDistanceWeight(float pDistanceSqr, float pMinDistanceSqr, float pMaxDistanceSqr)
		{
			return mathextension.inverse_lerp_clamped(
				math.abs(pDistanceSqr - pMinDistanceSqr),
				pMaxDistanceSqr - pMinDistanceSqr,
				0f
			);
		}
	}
}