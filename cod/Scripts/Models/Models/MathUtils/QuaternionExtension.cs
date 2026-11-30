using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.MathUtils
{
	public static class QuaternionExtension
	{
		public static Quaternion Diff([In][IsReadOnly] ref Quaternion a, [In][IsReadOnly] ref Quaternion b)
		{
			return default(Quaternion);
		}

		public static Quaternion RotationTo([In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, float eps)
		{
			return default(Quaternion);
		}

		public static void QuaternionMultiplication(ReadOnlySpan<float> data1, ReadOnlySpan<float> data2, Span<float> resultData)
		{
		}

		public static void TransformVectorByQuaternion(ReadOnlySpan<float> vectorData, ReadOnlySpan<float> quaternionData, Span<float> resultData)
		{
		}

		public static void QuaternionCopy(float[] fromData, int fromPointer, float[] toData, int toPointer)
		{
		}

		public static Vector3 GetEulerFromQuaternion([In][IsReadOnly] ref Quaternion q)
		{
			return default(Vector3);
		}

		public static float YawFromQuaternion(float x, float y, float z, float w)
		{
			return 0f;
		}

		public static Vector3 CalculateQuaternionBasisX([In][IsReadOnly] ref Quaternion q)
		{
			return default(Vector3);
		}

		public static Vector3 CalculateQuaternionBasisY([In][IsReadOnly] ref Quaternion q)
		{
			return default(Vector3);
		}

		public static Vector3 CalculateQuaternionBasisZ([In][IsReadOnly] ref Quaternion q)
		{
			return default(Vector3);
		}

		public static float CalculateVectorXOnBasis([In][IsReadOnly] ref Vector3 vector, [In][IsReadOnly] ref Quaternion basisQuaternion)
		{
			return 0f;
		}

		public static float CalculateVectorYOnBasis([In][IsReadOnly] ref Vector3 vector, [In][IsReadOnly] ref Quaternion basisQuaternion)
		{
			return 0f;
		}

		public static float CalculateVectorZOnBasis([In][IsReadOnly] ref Vector3 vector, [In][IsReadOnly] ref Quaternion basisQuaternion)
		{
			return 0f;
		}

		public static Quaternion CalculateQuaternionFromEulerDegree(float x, float y, float z)
		{
			return default(Quaternion);
		}

		public static Quaternion CalculateQuaternionFromEulerRad(float x, float y, float z)
		{
			return default(Quaternion);
		}

		public static Quaternion CalculateQuaternionFromYaw(float yaw)
		{
			return default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void LerpUnclamped([In][IsReadOnly] ref Quaternion a, [In][IsReadOnly] ref Quaternion b, float t, out Quaternion result)
		{
			result = default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector4 ToVector4(this Quaternion q)
		{
			return default(Vector4);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Quaternion ToQuaternion(this Vector4 v)
		{
			return default(Quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsFinite([In][IsReadOnly] ref Quaternion q)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNormalized([In][IsReadOnly] ref Quaternion q)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsValidOrientation([In][IsReadOnly] ref Quaternion q)
		{
			return false;
		}
	}
}
