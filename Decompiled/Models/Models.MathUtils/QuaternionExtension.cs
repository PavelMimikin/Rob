using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.MathUtils;

public static class QuaternionExtension
{
	public static Quaternion Diff(in Quaternion a, in Quaternion b)
	{
		return default;
	}

	public static Quaternion RotationTo(in Vector3 a, in Vector3 b, float eps)
	{
		return default;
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

	public static Vector3 GetEulerFromQuaternion(in Quaternion q)
	{
		return default;
	}

	public static float YawFromQuaternion(float x, float y, float z, float w)
	{
		return 0f;
	}

	public static Vector3 CalculateQuaternionBasisX(in Quaternion q)
	{
		return default;
	}

	public static Vector3 CalculateQuaternionBasisY(in Quaternion q)
	{
		return default;
	}

	public static Vector3 CalculateQuaternionBasisZ(in Quaternion q)
	{
		return default;
	}

	public static float CalculateVectorXOnBasis(in Vector3 vector, in Quaternion basisQuaternion)
	{
		return 0f;
	}

	public static float CalculateVectorYOnBasis(in Vector3 vector, in Quaternion basisQuaternion)
	{
		return 0f;
	}

	public static float CalculateVectorZOnBasis(in Vector3 vector, in Quaternion basisQuaternion)
	{
		return 0f;
	}

	public static Quaternion CalculateQuaternionFromEulerDegree(float x, float y, float z)
	{
		return default;
	}

	public static Quaternion CalculateQuaternionFromEulerRad(float x, float y, float z)
	{
		return default;
	}

	public static Quaternion CalculateQuaternionFromYaw(float yaw)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void LerpUnclamped(in Quaternion a, in Quaternion b, float t, out Quaternion result)
	{
		result = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector4 ToVector4(this Quaternion q)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Quaternion ToQuaternion(this Vector4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsFinite(in Quaternion q)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNormalized(in Quaternion q)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsValidOrientation(in Quaternion q)
	{
		return false;
	}
}
