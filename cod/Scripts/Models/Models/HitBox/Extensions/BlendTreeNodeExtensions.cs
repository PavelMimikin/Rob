using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.HitBox.Extensions
{
	public static class BlendTreeNodeExtensions
	{
		public static void LerpBonesDataWithoutNormalization(ReadOnlySpan<int> quaternionIndices, ReadOnlySpan<int> scalarIndices, int bonesDataSize, int boneDataSize, ReadOnlySpan<float> leftBonesData, ReadOnlySpan<float> rightBonesData, float leftWeight, float rightWeight, Span<float> resultBonesData)
		{
		}

		public static void NormalizeBonesDataQuaternions([In][IsReadOnly] ref Span<float> bonesData, int boneDataSize, int bonesDataSize, ReadOnlySpan<int> quaternionIndices)
		{
		}
	}
}
