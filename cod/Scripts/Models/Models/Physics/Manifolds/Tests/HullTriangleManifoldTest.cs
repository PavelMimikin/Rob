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
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests
{
	public static class HullTriangleManifoldTest
	{
		private static float3[] _facePolygonVerticesCache;

		private static float3[] _clippingPolygonCache;

		private static ManifoldPointNative[] _nativeManifolds;

		public const int MaxContactsCount = 4;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<HullTriangleManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref HullTriangleManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref Vector3 a2, [In][IsReadOnly] ref Vector3 b2, [In][IsReadOnly] ref Vector3 c2, byte surfaceType2, int maxContactPoints, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static int HullTriangleTest([In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref Vector3 a2, [In][IsReadOnly] ref Vector3 b2, [In][IsReadOnly] ref Vector3 c2, byte surfaceType2, [In][IsReadOnly] ref Span<float3> facePolygonVerticesCache, [In][IsReadOnly] ref Span<float3> clippingPolygonCache, int maxContactPoints, [In][IsReadOnly] ref Span<ManifoldPointNative> manifolds)
		{
			return 0;
		}
	}
}
