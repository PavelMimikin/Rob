using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.MathUtils
{
	public static class Matrix4x4Extension
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateIdentity([In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateSurfaceRotationMatrix(float surfaceNormalX, float surfaceNormalY, float surfaceNormalZ, float rightVectorX, float rightVectorY, float rightVectorZ, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateTransformMatrix([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void CreateRotationMatrixAxisY(float angleRad, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Multiply([In][IsReadOnly] ref Span<float> a, [In][IsReadOnly] ref Span<float> b, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetBasisX([In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetBasisY([In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetBasisZ([In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetBasisByIndex([In][IsReadOnly] ref Span<float> transformMatrix, int index)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void GetBasisByIndex([In][IsReadOnly] ref Span<float> transformMatrix, int index, out float x, out float y, out float z)
		{
			x = default(float);
			y = default(float);
			z = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void GetPosition([In][IsReadOnly] ref Span<float> transformMatrix, out float x, out float y, out float z)
		{
			x = default(float);
			y = default(float);
			z = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 GetPosition([In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 TransformPointWorldToLocal([In][IsReadOnly] ref Vector3 worldPoint, [In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TransformPointWorldToLocal(float worldPointX, float worldPointY, float worldPointZ, [In][IsReadOnly] ref Span<float> transformMatrix, out float localPointX, out float localPointY, out float localPointZ)
		{
			localPointX = default(float);
			localPointY = default(float);
			localPointZ = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 TransformDirectionWorldToLocal([In][IsReadOnly] ref Vector3 worldDirection, [In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TransformDirectionWorldToLocal(float worldDirectionX, float worldDirectionY, float worldDirectionZ, [In][IsReadOnly] ref Span<float> transformMatrix, out float localDirectionX, out float localDirectionY, out float localDirectionZ)
		{
			localDirectionX = default(float);
			localDirectionY = default(float);
			localDirectionZ = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 TransformPointLocalToWorld([In][IsReadOnly] ref Vector3 localPoint, [In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TransformPointLocalToWorld(float localPointX, float localPointY, float localPointZ, [In][IsReadOnly] ref Span<float> transformMatrix, out float worldPointX, out float worldPointY, out float worldPointZ)
		{
			worldPointX = default(float);
			worldPointY = default(float);
			worldPointZ = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 TransformDirectionLocalToWorld([In][IsReadOnly] ref Vector3 localDirection, [In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TransformDirectionLocalToWorld(float localDirectionX, float localDirectionY, float localDirectionZ, [In][IsReadOnly] ref Span<float> transformMatrix, out float worldDirectionX, out float worldDirectionY, out float worldDirectionZ)
		{
			worldDirectionX = default(float);
			worldDirectionY = default(float);
			worldDirectionZ = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TransformPoint(float pointX, float pointY, float pointZ, [In][IsReadOnly] ref Span<float> transformMatrix, out float resultX, out float resultY, out float resultZ)
		{
			resultX = default(float);
			resultY = default(float);
			resultZ = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 TransformPoint([In][IsReadOnly] ref Vector3 point, [In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void TransformDirection(float directionX, float directionY, float directionZ, [In][IsReadOnly] ref Span<float> transformMatrix, out float resultX, out float resultY, out float resultZ)
		{
			resultX = default(float);
			resultY = default(float);
			resultZ = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 TransformDirection([In][IsReadOnly] ref Vector3 direction, [In][IsReadOnly] ref Span<float> transformMatrix)
		{
			return default(Vector3);
		}

		public static void ProjectVectorOnXZ(float vectorX, float vectorY, float vectorZ, [In][IsReadOnly] ref Span<float> transformMatrix, out float projectionVectorX, out float projectionVectorY, out float projectionVectorZ)
		{
			projectionVectorX = default(float);
			projectionVectorY = default(float);
			projectionVectorZ = default(float);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InverseTransform([In][IsReadOnly] ref Span<float> transformMatrix, [In][IsReadOnly] ref Span<float> result)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InverseTransform([In][IsReadOnly] ref Span<float> transformMatrix)
		{
		}

		public static void Transform1to2([In][IsReadOnly] ref Span<float> transformMatrix1, [In][IsReadOnly] ref Span<float> transformMatrix2, [In][IsReadOnly] ref Span<float> result)
		{
		}
	}
}
