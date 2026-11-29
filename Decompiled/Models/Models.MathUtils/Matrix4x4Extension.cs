using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.MathUtils;

public static class Matrix4x4Extension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateIdentity(in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateSurfaceRotationMatrix(float surfaceNormalX, float surfaceNormalY, float surfaceNormalZ, float rightVectorX, float rightVectorY, float rightVectorZ, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateTransformMatrix(in Vector3 position, in Quaternion orientation, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CreateRotationMatrixAxisY(float angleRad, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Multiply(in Span<float> a, in Span<float> b, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 GetBasisX(in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 GetBasisY(in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 GetBasisZ(in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 GetBasisByIndex(in Span<float> transformMatrix, int index)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GetBasisByIndex(in Span<float> transformMatrix, int index, out float x, out float y, out float z)
	{
		x = default;
		y = default;
		z = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GetPosition(in Span<float> transformMatrix, out float x, out float y, out float z)
	{
		x = default;
		y = default;
		z = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 GetPosition(in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 TransformPointWorldToLocal(in Vector3 worldPoint, in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void TransformPointWorldToLocal(float worldPointX, float worldPointY, float worldPointZ, in Span<float> transformMatrix, out float localPointX, out float localPointY, out float localPointZ)
	{
		localPointX = default;
		localPointY = default;
		localPointZ = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 TransformDirectionWorldToLocal(in Vector3 worldDirection, in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void TransformDirectionWorldToLocal(float worldDirectionX, float worldDirectionY, float worldDirectionZ, in Span<float> transformMatrix, out float localDirectionX, out float localDirectionY, out float localDirectionZ)
	{
		localDirectionX = default;
		localDirectionY = default;
		localDirectionZ = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 TransformPointLocalToWorld(in Vector3 localPoint, in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void TransformPointLocalToWorld(float localPointX, float localPointY, float localPointZ, in Span<float> transformMatrix, out float worldPointX, out float worldPointY, out float worldPointZ)
	{
		worldPointX = default;
		worldPointY = default;
		worldPointZ = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 TransformDirectionLocalToWorld(in Vector3 localDirection, in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void TransformDirectionLocalToWorld(float localDirectionX, float localDirectionY, float localDirectionZ, in Span<float> transformMatrix, out float worldDirectionX, out float worldDirectionY, out float worldDirectionZ)
	{
		worldDirectionX = default;
		worldDirectionY = default;
		worldDirectionZ = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void TransformPoint(float pointX, float pointY, float pointZ, in Span<float> transformMatrix, out float resultX, out float resultY, out float resultZ)
	{
		resultX = default;
		resultY = default;
		resultZ = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 TransformPoint(in Vector3 point, in Span<float> transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void TransformDirection(float directionX, float directionY, float directionZ, in Span<float> transformMatrix, out float resultX, out float resultY, out float resultZ)
	{
		resultX = default;
		resultY = default;
		resultZ = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 TransformDirection(in Vector3 direction, in Span<float> transformMatrix)
	{
		return default;
	}

	public static void ProjectVectorOnXZ(float vectorX, float vectorY, float vectorZ, in Span<float> transformMatrix, out float projectionVectorX, out float projectionVectorY, out float projectionVectorZ)
	{
		projectionVectorX = default;
		projectionVectorY = default;
		projectionVectorZ = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void InverseTransform(in Span<float> transformMatrix, in Span<float> result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void InverseTransform(in Span<float> transformMatrix)
	{
	}

	public static void Transform1to2(in Span<float> transformMatrix1, in Span<float> transformMatrix2, in Span<float> result)
	{
	}
}
