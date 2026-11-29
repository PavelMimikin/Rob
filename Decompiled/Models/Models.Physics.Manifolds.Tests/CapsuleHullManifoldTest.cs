using System;
using System.Numerics;
using Models.MathUtils.EPAData;
using Models.MathUtils.GJKData;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests;

public static class CapsuleHullManifoldTest
{
	private const int _gjkMaxIterationsCount = 20;

	private const int _epaMaxIterationsCount = 20;

	private static GJKSimplexData _gjkSimplexData;

	private static EPAResultData _epaResultData;

	private static EPACacheData _epaCacheData;

	private static float3[] _polygon1;

	private static float3[] _polygon2;

	private static float3[] _localPolygon1;

	private static float3[] _clippingPolygonCache;

	public const int MaxContactsCount = 2;

	public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<CapsuleHullManifoldTestInput> TestDelegate;

	private static int Test(in CapsuleHullManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory)
	{
		return 0;
	}

	public static int Test(in Vector3 position1, in Quaternion orientation1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, in HullShapeData hull2, byte surfaceType2, int maxContactsCount, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}

	private static int CapsuleHullTest(in float4x4 transformMatrix1, float length1, float radius1, byte surfaceType1, float margin1, in float4x4 transformMatrix2, in HullShapeData hull2, byte surfaceType2, int maxContactsCount, in Span<ManifoldPointNative> manifolds, in Span<float3> polygon1Cache, in Span<float3> polygon2Cache, in Span<float3> localPolygon1Cache, in Span<float3> clippingPolygonCache, ref GJKSimplexData gjkSimplexData, ref EPAResultData epaResultData, ref EPACacheData epaCacheData)
	{
		return 0;
	}
}
