using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using RaycastHit = Unity.Physics.RaycastHit;

namespace Boids
{
	[UpdateAfter(typeof(BoidGroupingSystem))]
	public partial struct BoidCollisionSystem : ISystem
	{
		public void OnCreate(ref SystemState pState)
		{
			pState.RequireForUpdate<PhysicsWorldSingleton>();
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState pState)
		{
			PhysicsWorldSingleton lPhysicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();

			foreach (var (lTransform, lBoid) in SystemAPI.Query<RefRW<LocalTransform>, RefRW<BoidComponent>>())
			{
				if (lPhysicsWorld.PhysicsWorld.CastRay(
					new RaycastInput {
						Start = lTransform.ValueRO.Position,
						End = lTransform.ValueRO.Position + lBoid.ValueRO.direction * lBoid.ValueRO.raycastLength,
						Filter = CollisionFilter.Default,
					},
					out RaycastHit lHit
				))
				{
					lBoid.ValueRW.direction = -lBoid.ValueRO.direction;

					// Debug.DrawLine(
					// 	lTransform.ValueRO.Position,
					// 	lHit.Position,
					// 	Color.green
					// );
					// Debug.DrawLine(
					// 	lHit.Position,
					// 	lTransform.ValueRO.Position + lBoid.ValueRO.direction * lBoid.ValueRO.raycastLength,
					// 	Color.red
					// );
				}
				// else
				// {
				// 	Debug.DrawLine(
				// 		lTransform.ValueRO.Position,
				// 		lTransform.ValueRO.Position + lBoid.ValueRO.direction * lBoid.ValueRO.raycastLength,
				// 		Color.green
				// 	);
				// }
			}
		}
	}
}