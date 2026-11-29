using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Models.MathUtils;

public static class VectorExtension
{
	public static void MultiplyByScalar(Span<float> vector, float scalar)
	{
	}

	public static void MultiplyByScalar(float[] vector, float scalar, float[] result)
	{
	}

	public static void Sum(ReadOnlySpan<float> vector1, ReadOnlySpan<float> vector2, Span<float> result)
	{
	}

	public static void Sum(float[] vector1, float[] vector2, float[] result)
	{
	}

	public static void Sub(float[] vector1, int pointer1, float[] vector2, int pointer2, float[] result, int resultPointer)
	{
	}

	public static void Sub(float[] vector1, float[] vector2, float[] result)
	{
	}

	public static float Dot(float[] vector1, int pointer1, float[] vector2, int pointer2)
	{
		return 0f;
	}

	public static float DotWithMatrix3x3Column(float[] vector, int vectorPointer, float[] matrix, int matrixPointer, int columnIndex)
	{
		return 0f;
	}

	public static float DotWithMatrix3x3Row(float[] vector, int vectorPointer, float[] matrix, int matrixPointer, int rowIndex)
	{
		return 0f;
	}

	public static void Copy(float[] from, float[] to)
	{
	}

	public static Vector3 Abs(Vector3 vector)
	{
		return default;
	}

	public static Quaternion ToRotation(Vector3 direction)
	{
		return default;
	}

	public static float3 CalculatePlaneTangentByNormal(in float3 normal)
	{
		return default;
	}

	public static void CalculatePlaneTangentsByNormal(in Vector3 normal, out Vector3 tangent1, out Vector3 tangent2)
	{
		tangent1 = default;
		tangent2 = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GetAngle(in Vector3 xAxis, in Vector3 yAxis, in Vector3 v)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GetAngle(in float3 xAxis, in float3 yAxis, in float3 v)
	{
		return 0f;
	}

	public static Vector3 ProjectOldVelocityToNewGround(in Vector3 oldVelocity, in Vector3 groundNormal)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsFinite(in Vector3 v)
	{
		return false;
	}
}
