using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Boids
{
	public partial struct BoidSpawningSystem : ISystem
	{
		[BurstCompile]
		public void OnCreate(ref SystemState pState)
		{
			pState.RequireForUpdate<BoidSpawnerComponent>();
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState pState)
		{
			pState.Enabled = false;
			BoidSpawnerComponent lSpawner = SystemAPI.GetSingleton<BoidSpawnerComponent>();
			Random lRandom = new Random(123);

			for (int i = 0; i < lSpawner.spawnAmount; i++)
			{
				Entity lEntity = pState.EntityManager.Instantiate(lSpawner.boidEntity);

				RefRW<LocalTransform> lTransform = SystemAPI.GetComponentRW<LocalTransform>(lEntity);
				lTransform.ValueRW.Position = lRandom.NextFloat3(-lSpawner.spawnZone.Extents, lSpawner.spawnZone.Extents);

				RefRW<BoidComponent> lBoid = SystemAPI.GetComponentRW<BoidComponent>(lEntity);
				lBoid.ValueRW.direction = math.rotate(lRandom.NextQuaternionRotation(), new float3(1, 0, 0));
			}
		}
	}
}