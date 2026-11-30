using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Models.MathUtils
{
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
			return default(Vector3);
		}

		public static Quaternion ToRotation(Vector3 direction)
		{
			return default(Quaternion);
		}

		public static float3 CalculatePlaneTangentByNormal([In][IsReadOnly] ref float3 normal)
		{
			return default(float3);
		}

		public static void CalculatePlaneTangentsByNormal([In][IsReadOnly] ref Vector3 normal, out Vector3 tangent1, out Vector3 tangent2)
		{
			tangent1 = default(Vector3);
			tangent2 = default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float GetAngle([In][IsReadOnly] ref Vector3 xAxis, [In][IsReadOnly] ref Vector3 yAxis, [In][IsReadOnly] ref Vector3 v)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float GetAngle([In][IsReadOnly] ref float3 xAxis, [In][IsReadOnly] ref float3 yAxis, [In][IsReadOnly] ref float3 v)
		{
			return 0f;
		}

		public static Vector3 ProjectOldVelocityToNewGround([In][IsReadOnly] ref Vector3 oldVelocity, [In][IsReadOnly] ref Vector3 groundNormal)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsFinite([In][IsReadOnly] ref Vector3 v)
		{
			return false;
		}
	}
}
