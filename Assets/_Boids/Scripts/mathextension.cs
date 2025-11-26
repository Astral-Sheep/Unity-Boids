using Unity.Burst;
using Unity.Mathematics;

namespace Boids
{
	[BurstCompile]
	public static class mathextension
	{
		[BurstCompile]
		public static float inverse_lerp(float t, float a, float b)
		{
			return (t - a) / (b - a);
		}

		[BurstCompile]
		public static float inverse_lerp_clamped(float t, float a, float b)
		{
			return math.clamp(inverse_lerp(t, a, b), 0f, 1f);
		}
	}
}