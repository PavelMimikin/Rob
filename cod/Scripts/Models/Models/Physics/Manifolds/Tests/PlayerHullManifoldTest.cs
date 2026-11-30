using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests
{
	public static class PlayerHullManifoldTest
	{
		public const int MaxContactsCount = 1;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<PlayerHullManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref PlayerHullManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, [In][IsReadOnly] ref HullShapeData hull2, byte surfaceType2, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}
	}
}
