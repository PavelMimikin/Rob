using System;
using System.Numerics;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests;

public static class BoxStaticCapsuleManifoldTest
{
	private static class ClosestLineBoxPointsContext
	{
		public static readonly float[] sign;

		public static readonly float[] s;

		public static readonly float[] v;

		public static readonly float[] v2;

		public static readonly float[] h;

		public static readonly int[] region;

		public static readonly float[] tanchor;

		public static readonly float[] tmp;

		public const float tanchorEps = 1E-19f;
	}

	public const int MaxContactsCount = 4;

	public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<BoxCapsuleManifoldTestInput> TestDelegate;

	private static int Test(in BoxCapsuleManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory)
	{
		return 0;
	}

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, in Vector3 position2, in Quaternion orientation2, float length2, float radius2, byte surfaceType2, float margin2, int maxc, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}

	private static int SphereSphereTest(in Vector3 position1, in Quaternion orientation1, in Vector3 spherePosition1, float radius1, byte surfaceType1, in Vector3 position2, in Quaternion orientation2, in Vector3 spherePosition2, float radius2, byte surfaceType2, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}

	private static void ClosestLineBoxPoints(Vector3 p1, Vector3 p2, Vector3 boxPosition, Quaternion boxOrientation, float boxWidth, float boxHeight, float boxLength, out Vector3 linePoint, out Vector3 boxPoint)
	{
		linePoint = default;
		boxPoint = default;
	}
}
