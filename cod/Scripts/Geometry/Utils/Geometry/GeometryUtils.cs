using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.Geometry
{
	public static class GeometryUtils
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TestPlanesAABB([In][IsReadOnly] ref NativeArray<Plane> planes, Bounds bounds)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TestPlanesAABBList([In][IsReadOnly] ref NativeList<Plane> planes, Bounds bounds)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float PointToRectDistanceSqr(float2 rectMin, float2 rectMax, float2 rectCenter, float2 point)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool RectIntersection(float2 aMin, float2 aMax, float2 bMin, float2 bMax)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float GetScreenRelativeHeight(float size, float distance, float cameraFieldOfView)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float GetScreenRelativeHeight(float size, float distance, float cameraFieldOfView, float lodBias)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPointInsideTriangle(float2 checkedPoint, float2 vertex0, float2 vertex1, float2 vertex2)
		{
			return false;
		}

		public static bool TryEnsureCamera(ref Camera camera)
		{
			return false;
		}

		public static bool IsNaN(this Vector3 vector3)
		{
			return false;
		}

		public static bool IsNaN(this float3 vector3)
		{
			return false;
		}

		public static float3 GetTriangleNormal(float3 vertex0, float3 vertex1, float3 vertex2)
		{
			return default(float3);
		}

		public static float GetTriangleArea(float3 a, float3 b, float3 c)
		{
			return 0f;
		}

		public static float3 GetTriangleCenter(float3 vertex0, float3 vertex1, float3 vertex2)
		{
			return default(float3);
		}

		public static ValueTuple<float2, float2, float2> GetViewSpaceBoundsForTriangle(float3 vertex0, float3 vertex1, float3 vertex2, float3 cameraForward, float3 cameraUp, float3 cameraRight)
		{
			return default(ValueTuple<float2, float2, float2>);
		}
	}
}
