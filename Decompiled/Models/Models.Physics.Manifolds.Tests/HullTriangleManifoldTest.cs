using System;
using System.Numerics;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests;

public static class HullTriangleManifoldTest
{
	private static float3[] _facePolygonVerticesCache;

	private static float3[] _clippingPolygonCache;

	private static ManifoldPointNative[] _nativeManifolds;

	public const int MaxContactsCount = 4;

	public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<HullTriangleManifoldTestInput> TestDelegate;

	private static int Test(in HullTriangleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory)
	{
		return 0;
	}

	public static int Test(in Vector3 position1, in Quaternion orientation1, in HullShapeData hull1, byte surfaceType1, in Vector3 a2, in Vector3 b2, in Vector3 c2, byte surfaceType2, int maxContactPoints, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}

	private static int HullTriangleTest(in float4x4 transformMatrix1, in HullShapeData hull1, byte surfaceType1, in Vector3 a2, in Vector3 b2, in Vector3 c2, byte surfaceType2, in Span<float3> facePolygonVerticesCache, in Span<float3> clippingPolygonCache, int maxContactPoints, in Span<ManifoldPointNative> manifolds)
	{
		return 0;
	}
}
