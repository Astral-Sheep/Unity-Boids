using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Boids
{
	[UpdateAfter(typeof(BoidGroupingSystem))]
	[UpdateAfter(typeof(BoidCollisionSystem))]
	public partial struct BoidMovementSystem : ISystem
	{
		[BurstCompile]
		public void OnUpdate(ref SystemState pState)
		{
			float lDeltaTime = SystemAPI.Time.DeltaTime;

			foreach (var (lTransform, lBoid) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<BoidComponent>>())
			{
				lTransform.ValueRW.Rotation = quaternion.LookRotation(lBoid.ValueRO.direction, math.up());
				lTransform.ValueRW.Position += lBoid.ValueRO.direction * lBoid.ValueRO.speed * lDeltaTime;
			}
		}
	}
}