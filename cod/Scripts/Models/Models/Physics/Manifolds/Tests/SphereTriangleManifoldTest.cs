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
	public static class SphereTriangleManifoldTest
	{
		public const int MaxContactsCount = 1;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<SphereTriangleManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref SphereTriangleManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, float radius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 a2, [In][IsReadOnly] ref Vector3 b2, [In][IsReadOnly] ref Vector3 c2, byte surfaceType2, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}
	}
}
