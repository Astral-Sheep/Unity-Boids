using Unity.Entities;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace Boids
{
	public struct BoidComponent : IComponentData
	{
		public float3 direction;
		public float speed;
		public float fov;
		public float randomMovementAngle;
		public float raycastLength;

		public float directionStrength;

		public float minRepulsionDistanceSqr;
		public float maxRepulsionDistanceSqr;
		public float repulsionStrength;

		public float minAlignmentDistanceSqr;
		public float maxAlignmentDistanceSqr;
		public float alignmentStrength;

		public float minAttractionDistanceSqr;
		public float maxAttractionDistanceSqr;
		public float attractionStrength;
	}

	public class BoidAuthoring : MonoBehaviour
	{
		[Min(.1f)] public float speed = 2f;
		[Min(.5f)] public float fov = 45f;
		[Min(.1f)] public float randomMovementAngle = 30f;

		[Header("Group behaviour")]
		[Min(.1f)] public float directionStrength = 5f;
		[Min(.1f)] public float attractionDistance = 10f;
		[Min(.1f)] public float attractionStrength = 5f;
		[Min(.1f)] public float alignmentDistance = 5f;
		[Min(.1f)] public float alignmentStrength = 2f;
		[Min(.1f)] public float repulsionDistance = 2f;
		[Min(.1f)] public float repulsionStrength = 10f;

		[Header("Collisions")]
		[Min(.1f)]public float raycastLength = 1f;

#if UNITY_EDITOR
		[Header("Editor Only")]
		[SerializeField, Min(3)] private int meshResolution = 12;
#endif //UNITY_EDITOR

		private class BoidAuthoringBaker : Baker<BoidAuthoring>
		{
			public override void Bake(BoidAuthoring pAuthoring)
			{
				Entity lEntity = GetEntity(TransformUsageFlags.Dynamic);
				AddComponent(lEntity, new BoidComponent {
					speed = pAuthoring.speed,
					fov = math.radians(pAuthoring.fov),
					randomMovementAngle = math.radians(pAuthoring.randomMovementAngle),

					directionStrength = pAuthoring.directionStrength,

					minRepulsionDistanceSqr = 0f,
					maxRepulsionDistanceSqr = pAuthoring.repulsionDistance * pAuthoring.repulsionDistance,
					repulsionStrength = pAuthoring.repulsionStrength,

					minAlignmentDistanceSqr = pAuthoring.repulsionDistance * pAuthoring.repulsionDistance,
					maxAlignmentDistanceSqr = pAuthoring.alignmentDistance * pAuthoring.alignmentDistance,
					alignmentStrength = pAuthoring.alignmentStrength,

					minAttractionDistanceSqr = pAuthoring.alignmentDistance * pAuthoring.alignmentDistance,
					maxAttractionDistanceSqr = pAuthoring.attractionDistance * pAuthoring.attractionDistance,
					attractionStrength = pAuthoring.attractionStrength,

					raycastLength = pAuthoring.raycastLength,
				});
			}
		}

#if UNITY_EDITOR
		protected void OnValidate()
		{
			alignmentDistance = Mathf.Min(alignmentDistance, attractionDistance);
			repulsionDistance = Mathf.Min(repulsionDistance, alignmentDistance);

			if (GetComponent<MeshFilter>() is {} lMeshFilter && (lMeshFilter.sharedMesh == null || lMeshFilter.sharedMesh.vertexCount != meshResolution + 1))
			{
				Vector3[] lVertices = new Vector3[meshResolution + 1];
				lVertices[0] = new Vector3(0f, 0f, .5f);

				for (int i = 1; i < lVertices.Length; i++)
				{
					float lAngle = 2f * Mathf.PI * (i - 1) / (lVertices.Length - 1);
					lVertices[i] = new Vector3(
						Mathf.Cos(lAngle) * .25f,
						Mathf.Sin(lAngle) * .25f,
						-.5f
					);
				}

				int[] lTriangles = new int[(lVertices.Length - 1) * 3 + (lVertices.Length - 3) * 3];

				for (int i = 0; i < lVertices.Length - 1; i++)
				{
					int lIndex = i * 3;
					lTriangles[lIndex] = 0;
					lTriangles[lIndex + 1] = i + 1;
					lTriangles[lIndex + 2] = (i + 1) % (lVertices.Length - 1) + 1;
				}

				int lOffset = (lVertices.Length - 1) * 3;

				for (int i = 0; i < lVertices.Length - 3; i++)
				{
					int lIndex = lOffset + i * 3;
					lTriangles[lIndex] = 1;
					lTriangles[lIndex + 1] = i + 3;
					lTriangles[lIndex + 2] = i + 2;
				}

				Mesh lMesh = new Mesh {
					vertices = lVertices,
					triangles = lTriangles
				};
				lMesh.RecalculateNormals();
				lMesh.RecalculateTangents();

				AssetDatabase.CreateAsset(lMesh, "Assets/_Boids/Meshes/Cone.asset");
				AssetDatabase.SaveAssets();

				lMeshFilter.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Boids/Meshes/Cone.asset");
			}
		}

		protected void OnDrawGizmos()
		{
			DrawGizmos(.25f);
		}

		protected void OnDrawGizmosSelected()
		{
			DrawGizmos(1f);
		}

		protected void DrawGizmos(float pAlpha)
		{
			Color lColor = new Color(1f, 0f, 0f, pAlpha);
			Gizmos.color = lColor;
			Gizmos.DrawWireSphere(transform.position, repulsionDistance);

			lColor = new Color(0f, 1f, 0f, pAlpha);
			Gizmos.color = lColor;
			Gizmos.DrawWireSphere(transform.position, alignmentDistance);

			lColor = new Color(0f, 1f, 1f, pAlpha);
			Gizmos.color = lColor;
			Gizmos.DrawWireSphere(transform.position, attractionDistance);
		}
#endif //UNITY_EDITOR
	}
}