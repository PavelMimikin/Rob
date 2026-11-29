using System;
using System.Numerics;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests;

public static class RoundedBoxBoxManifoldTest
{
	private const int _polygon1Length = 8;

	private const int _polygon2Length = 8;

	private static readonly Vector3[] _polygon1;

	private static readonly Vector3[] _polygon2;

	private const int _gjkMaxIterations = 15;

	private const int _epaMaxIterations = 15;

	public const int MaxContactsCount = 1;

	public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<RoundedBoxBoxManifoldTestInput> TestDelegate;

	private static int Test(in RoundedBoxBoxManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory)
	{
		return 0;
	}

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, float roundRadius1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, float width2, float height2, float length2, byte surfaceType2, float margin2, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}
}
