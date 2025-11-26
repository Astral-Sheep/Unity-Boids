using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Boids
{
	public struct BoidSpawnerComponent : IComponentData
	{
		public Entity boidEntity;
		public AABB spawnZone;
		public int spawnAmount;
	}

	public class BoidSpawnerAuthoring : MonoBehaviour
	{
		[SerializeField] protected GameObject boidPrefab;
		[SerializeField] protected Bounds spawnZone;
		[SerializeField, Min(0)] protected int spawnAmount = 10;
		[Space]
		[SerializeField] protected bool enableDebug = false;

		private class BoidSpawnerAuthoringBaker : Baker<BoidSpawnerAuthoring>
		{
			public override void Bake(BoidSpawnerAuthoring pAuthoring)
			{
				Entity lEntity = GetEntity(TransformUsageFlags.Dynamic);
				AddComponent(
					lEntity,
					new BoidSpawnerComponent {
						boidEntity = GetEntity(pAuthoring.boidPrefab, TransformUsageFlags.Dynamic),
						spawnZone = new AABB {
							Center = pAuthoring.spawnZone.center,
							Extents = pAuthoring.spawnZone.extents,
						},
						spawnAmount = pAuthoring.spawnAmount,
					}
				);
			}
		}

		protected void OnDrawGizmos()
		{
			if (!enableDebug)
				return;

			Color lColor = new Color(0f, 1f, 1f, .5f);
			Gizmos.color = lColor;
			Gizmos.DrawWireCube(spawnZone.center, spawnZone.size);
		}

		protected void OnDrawGizmosSelected()
		{
			if (!enableDebug)
				return;

			Gizmos.color = Color.cyan;
			Gizmos.DrawWireCube(spawnZone.center, spawnZone.size);
		}
	}
}