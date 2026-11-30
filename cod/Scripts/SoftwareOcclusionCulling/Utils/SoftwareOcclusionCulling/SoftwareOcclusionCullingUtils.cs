using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling
{
	public static class SoftwareOcclusionCullingUtils
	{
		private enum ClipPlanes
		{
			CLIP_PLANE_NONE = 0,
			CLIP_PLANE_NEAR = 1,
			CLIP_PLANE_LEFT = 2,
			CLIP_PLANE_RIGHT = 4,
			CLIP_PLANE_BOTTOM = 8,
			CLIP_PLANE_TOP = 16,
			CLIP_PLANE_SIDES = 30,
			CLIP_PLANE_ALL = 31
		}

		private enum ClippingTestResult
		{
			Inside = 0,
			Clipping = 1,
			Outside = 2
		}

		public const float ShadowBoundsMinimumY = -10f;

		private const float _epsilon = 1E-12f;

		private const int _directDepthTestPixelCount = 4;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float4x4 GetViewport(float cameraNearClipPlane, float cameraFarClipPlane, float width, float height)
		{
			return default(float4x4);
		}

		public static ValueTuple<Bounds, OrientedBoundingBoxData> CalculateShadowBoundsAndOBB(Bounds bounds, float3 lightForward, float minimumY)
		{
			return default(ValueTuple<Bounds, OrientedBoundingBoxData>);
		}

		public static float4[] CreateOBBMeshVertices()
		{
			return null;
		}

		public static int3[] CreateOBBMeshTriangles()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ProcessTriangles(float4 positionCS0, float4 positionCS1, float4 positionCS2, float2 positionVPS0, float2 positionVPS1, float2 positionVPS2, float nearClip, float4x4 occlusionBufferViewport, NativeArray<float4> frustumPlanes, int2 occlusionBufferSize, int2 occlusionBufferBucketSize, NativeArray<int2> bucketsXStartEnd, OcclusionBufferBucketsParallelWriters buckets)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void ProcessTriangle(float2 positionVPS0, float2 positionVPS1, float2 positionVPS2, float3 depths, int2 occlusionBufferSize, int2 occlusionBufferBucketSize, NativeArray<int2> bucketsXStartEnd, OcclusionBufferBucketsParallelWriters buckets)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static void TriangleClipping(float3 positionCS0, float3 positionCS1, float3 positionCS2, float3* resultVertices, NativeArray<float4> frustumPlanes, out int numTriangles)
		{
			numTriangles = default(int);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static int ClipPolygon(float3* outVtx, float3* inVtx, float4 plane, int n)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ClippingTestResult TestClipping(float3x3 vertices, float nearClip, bool isOrtho)
		{
			return ClippingTestResult.Inside;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ClippingTestResult TestClipPlane(ClipPlanes clipPlane, float3x3 vertices, float nearClip, bool isOrtho)
		{
			return ClippingTestResult.Inside;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool CullObjectAgainstOcclusionBuffer(bool previouslyVisible, float4x4 modelViewProjection, float nearClipPlane, float farClipPlane, int2 occlusionBuffer0Size, float2 occlusionViewport0Size, NativeArray<float> occlusionBuffer0, int2 occlusionBuffer1Size, float2 occlusionViewport1Size, NativeArray<float> occlusionBuffer1, int2 occlusionBuffer2Size, float2 occlusionViewport2Size, NativeArray<float> occlusionBuffer2)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void IncludeProjectedCorner(float4 positionCS, ref float2 positionNDCMin, ref float2 positionNDCMax)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int4 GetPixelBounds(int2 occlusionBufferSize, float2 viewportSize, float2 positionNDCMin, float2 positionNDCMax)
		{
			return default(int4);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int GetPixelCount(int4 pixelBounds)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool AtLeastOnePixelVisible(int occlusionBufferWidth, [In][IsReadOnly] ref NativeArray<float> occlusionBuffer, float minDepth, int4 pixelBounds)
		{
			return false;
		}
	}
}
