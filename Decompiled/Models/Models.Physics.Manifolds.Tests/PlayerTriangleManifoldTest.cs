using System;
using System.Numerics;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests;

public static class PlayerTriangleManifoldTest
{
	private const float _eps = 0.0001f;

	private const int _gjkMaxIterations = 8;

	private const int _epaMaxIterations = 8;

	private const int _polygon1Length = 2;

	private const int _polygon2Length = 3;

	private static readonly Vector3[] _polygon1;

	private static readonly Vector3[] _polygon2;

	public const int MaxContactsCount = 1;

	public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<PlayerTriangleManifoldTestInput> TestDelegate;

	private static int Test(in PlayerTriangleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory)
	{
		return 0;
	}

	public static int Test(in Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, in Vector3 a2, in Vector3 b2, in Vector3 c2, byte surfaceType2, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}

	private static bool IsPointProjectionInsideTriangle(in Vector3 pointProjection, in Vector3 triangleA, in Vector3 triangleB, in Vector3 triangleC, in Vector3 trianglePlaneNormal)
	{
		return false;
	}
}
