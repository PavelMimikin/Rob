using System;

namespace Models.HitBox.Extensions
{
	public static class Linear1dBlendTreeNodeExtensions
	{
		public const float WeightEps = 0.0001f;

		public static float[] CalculateIntervalInvLengths(ReadOnlySpan<float> weights)
		{
			return null;
		}

		public static void GetInterval(ReadOnlySpan<float> weights, ReadOnlySpan<float> intervalInvLengths, float weight, out int leftIndex, out int rightIndex, out float leftWeight, out float rightWeight)
		{
			leftIndex = default(int);
			rightIndex = default(int);
			leftWeight = default(float);
			rightWeight = default(float);
		}
	}
}
