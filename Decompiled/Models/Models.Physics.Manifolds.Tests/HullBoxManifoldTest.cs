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

public static class HullBoxManifoldTest
{
	public const int MaxContactsCount = 4;

	public static readonly PhysicsManifoldDelegates.ManifoldBatchTestDelegate<HullBoxManifoldTestInput> BatchTestDelegate;

	private static HullShapeData[] _boxHulls;

	private static HullHullManifoldTestInput[] _hullHullManifoldTestInputs;

	private static HullShapeData[] _hullHulls;

	private static HullBoxManifoldTestInput[] _hullBoxManifoldTestInputs;

	private static ManifoldSettings _innerManifoldSettings;

	private static readonly NarrowPhaseContactCache[] _innerContactCachesPrev;

	private static readonly NarrowPhaseContactCache[] _innerContactCaches;

	private static readonly ManifoldTestOutputPointer[] _innerManifoldTestOutputPointers;

	private static ManifoldPoint[] _innerOutputMemory;

	public static void Test(in Span<HullBoxManifoldTestInput> inputs, in ManifoldSettings settings, in Span<NarrowPhaseContactCache> contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in Span<ManifoldTestOutputPointer> outputPointers, in ManifoldPoint[] outputMemory)
	{
	}

	public static int Test(in Vector3 position1, in Quaternion orientation1, in HullShapeData hull1, byte surfaceType1, in Vector3 position2, in Quaternion orientation2, float width2, float height2, float length2, byte surfaceType2, float margin, int maxContactsCount, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}
}
