using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests
{
	public static class PlayerBoxManifoldTest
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

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<PlayerBoxManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref PlayerBoxManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, float width2, float height2, float length2, byte surfaceType2, float margin2, int maxc, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static int SphereSphereTest([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Vector3 spherePosition1, float radius1, byte surfaceType1, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, [In][IsReadOnly] ref Vector3 spherePosition2, float radius2, byte surfaceType2, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static void ClosestLineBoxPoints([In][IsReadOnly] ref Vector3 p1, [In][IsReadOnly] ref Vector3 p2, [In][IsReadOnly] ref Vector3 boxPosition, [In][IsReadOnly] ref Quaternion boxOrientation, float boxWidth, float boxHeight, float boxLength, out Vector3 linePoint, out Vector3 boxPoint)
		{
			linePoint = default(Vector3);
			boxPoint = default(Vector3);
		}
	}
}
