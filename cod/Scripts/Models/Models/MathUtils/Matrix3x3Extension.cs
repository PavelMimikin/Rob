using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.MathUtils
{
	public static class Matrix3x3Extension
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateScale([In][IsReadOnly] ref Span<float> result, float scale)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateDiagonal([In][IsReadOnly] ref Span<float> result, float value0, float value1, float value2)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateRotationMatrixByQuaternion([In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void MultiplyAxBxAT([In][IsReadOnly] ref Span<float> a, [In][IsReadOnly] ref Span<float> b, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Inverse([In][IsReadOnly] ref Span<float> matrix, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Copy([In][IsReadOnly] ref Span<float> source, [In][IsReadOnly] ref Span<float> destination)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetZero([In][IsReadOnly] ref Span<float> matrix)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Sum([In][IsReadOnly] ref Span<float> destination, [In][IsReadOnly] ref Span<float> source)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void MultiplyByScalar([In][IsReadOnly] ref Span<float> source, float scalar, [In][IsReadOnly] ref Span<float> destination)
		{
		}
	}
}
