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

		public static void Test([In][IsReadOnly] ref Span<HullBoxManifoldTestInput> inputs, [In][IsReadOnly] ref ManifoldSettings settings, [In][IsReadOnly] ref Span<NarrowPhaseContactCache> contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref Span<ManifoldTestOutputPointer> outputPointers, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2, float width2, float height2, float length2, byte surfaceType2, float margin, int maxContactsCount, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}
	}
}
