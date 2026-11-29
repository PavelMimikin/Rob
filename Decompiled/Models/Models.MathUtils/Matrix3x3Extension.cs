using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.MathUtils;

public static class Matrix3x3Extension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateScale(in Span<float> result, float scale)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateDiagonal(in Span<float> result, float value0, float value1, float value2)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateRotationMatrixByQuaternion(in Quaternion orientation, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void MultiplyAxBxAT(in Span<float> a, in Span<float> b, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Inverse(in Span<float> matrix, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Copy(in Span<float> source, in Span<float> destination)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetZero(in Span<float> matrix)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Sum(in Span<float> destination, in Span<float> source)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void MultiplyByScalar(in Span<float> source, float scalar, in Span<float> destination)
	{
	}
}
