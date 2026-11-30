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

		private static int Test([In][IsReadOnly] ref PlayerTriangleManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 a2, [In][IsReadOnly] ref Vector3 b2, [In][IsReadOnly] ref Vector3 c2, byte surfaceType2, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static bool IsPointProjectionInsideTriangle([In][IsReadOnly] ref Vector3 pointProjection, [In][IsReadOnly] ref Vector3 triangleA, [In][IsReadOnly] ref Vector3 triangleB, [In][IsReadOnly] ref Vector3 triangleC, [In][IsReadOnly] ref Vector3 trianglePlaneNormal)
		{
			return false;
		}
	}
}
