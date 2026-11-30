using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.Geometry
{
	public static class FrustumCullingUtils
	{
		private const float _shadowRegionEpsilon = 1E-06f;

		public static void BuildFrustumPolyhedron(Camera camera, float farClipPlane, Span<float3> vertices, Span<int4> edges, Span<Plane> planes)
		{
		}

		public static void CalculateShadowRegion(ReadOnlySpan<float3> vertices, ReadOnlySpan<int4> edges, ReadOnlySpan<Plane> frustumPlanes, Light light, NativeList<Plane> shadowPlanes)
		{
		}
	}
}
