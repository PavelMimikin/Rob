using System;
using System.Numerics;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests;

public static class RoundedBoxHullManifoldTest
{
	private const int _polygon1Length = 8;

	private static readonly Vector3[] _polygon1;

	private static Vector3[] _polygon2;

	private const int _gjkMaxIterations = 20;

	private const int _epaMaxIterations = 20;

	public const int MaxContactsCount = 1;

	public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<RoundedBoxHullManifoldTestInput> TestDelegate;

	private static int Test(in RoundedBoxHullManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory)
	{
		return 0;
	}

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, float roundRadius1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, in HullShapeData hull2, byte surfaceType2, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}
}
