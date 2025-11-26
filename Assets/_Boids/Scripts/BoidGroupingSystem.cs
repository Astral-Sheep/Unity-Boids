using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using Random = Unity.Mathematics.Random;

namespace Boids
{
	public partial struct BoidGroupingSystem : ISystem
	{
		private struct DirectionData
		{
			public float3 positionSum;
			public float weight;
		}

		private Random random;

		[BurstCompile]
		public void OnCreate(ref SystemState pState)
		{
			random = new Random(123);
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

					if (math.acos(math.dot(math.normalize(lOffset), math.normalize(lBoid.ValueRO.direction))) > lBoid.ValueRO.fov)
						continue;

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

				if (lAlone)
				{
					// float3 lDirection = lBoid.ValueRO.direction;
					// float lPhi = math.atan2(lDirection.z, lDirection.x);
					// float lTheta = math.atan2(lDirection.y, math.length(lDirection.xz));
					//
					// lPhi += random.NextFloat(-lBoid.ValueRO.randomMovementAngle, lBoid.ValueRO.randomMovementAngle) * lDeltaTime;
					// // lTheta += random.NextFloat(-lBoid.ValueRO.randomMovementAngle, lBoid.ValueRO.randomMovementAngle) * lDeltaTime;
					//
					// lBoid.ValueRW.direction = new float3(
					// 	math.cos(lPhi) * math.sin(lTheta),
					// 	math.cos(lTheta),
					// 	math.sin(lPhi) * math.sin(lTheta)
					// );
				}
				else
				{
					lBoid.ValueRW.direction = math.normalize(
						lBoid.ValueRO.direction * lBoid.ValueRO.directionStrength
						+ math.min(lRepulsionDirection.weight, 1) * lBoid.ValueRO.repulsionStrength * GetRepulsionDirection(lTransform.ValueRO, lRepulsionDirection)
						+ math.min(lAlignmentDirection.weight, 1) * lBoid.ValueRO.alignmentStrength * GetAlignmentDirection(lAlignmentDirection)
						+ math.min(lAttractionDirection.weight, 1) * lBoid.ValueRO.attractionStrength * GetAttractionDirection(lTransform.ValueRO, lAttractionDirection)
					);
				}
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