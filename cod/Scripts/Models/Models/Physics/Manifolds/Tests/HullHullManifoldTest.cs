using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.SAT.Data;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests
{
	public static class HullHullManifoldTest
	{
		[BurstCompile]
		private struct HullHullManifoldTestJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<float3> Position1;

			[ReadOnly]
			public NativeArray<quaternion> Orientation1;

			[ReadOnly]
			public NativeArray<int> Hull1VertexStartIndex;

			[ReadOnly]
			public NativeArray<int> Hull1VertexCount;

			[ReadOnly]
			public NativeArray<int> Hull1EdgeStartIndex;

			[ReadOnly]
			public NativeArray<int> Hull1EdgeCount;

			[ReadOnly]
			public NativeArray<int> Hull1FaceStartIndex;

			[ReadOnly]
			public NativeArray<int> Hull1FaceCount;

			[ReadOnly]
			public NativeArray<float3> Hull1Vertices;

			[ReadOnly]
			public NativeArray<HullHalfEdgeData> Hull1Edges;

			[ReadOnly]
			public NativeArray<HullFaceData> Hull1Faces;

			[ReadOnly]
			public NativeArray<PlaneData> Hull1Planes;

			[ReadOnly]
			public NativeArray<byte> SurfaceType1;

			[ReadOnly]
			public NativeArray<float3> Position2;

			[ReadOnly]
			public NativeArray<quaternion> Orientation2;

			[ReadOnly]
			public NativeArray<int> Hull2VertexStartIndex;

			[ReadOnly]
			public NativeArray<int> Hull2VertexCount;

			[ReadOnly]
			public NativeArray<int> Hull2EdgeStartIndex;

			[ReadOnly]
			public NativeArray<int> Hull2EdgeCount;

			[ReadOnly]
			public NativeArray<int> Hull2FaceStartIndex;

			[ReadOnly]
			public NativeArray<int> Hull2FaceCount;

			[ReadOnly]
			public NativeArray<float3> Hull2Vertices;

			[ReadOnly]
			public NativeArray<HullHalfEdgeData> Hull2Edges;

			[ReadOnly]
			public NativeArray<HullFaceData> Hull2Faces;

			[ReadOnly]
			public NativeArray<PlaneData> Hull2Planes;

			[ReadOnly]
			public NativeArray<byte> SurfaceType2;

			[ReadOnly]
			public int MaxContactsCount;

			[ReadOnly]
			public NativeArray<NarrowPhaseContactCacheNative> CachePrev;

			[ReadOnly]
			public int EdgesCacheBatchSize;

			public NativeArray<SATEdgeCacheData> EdgesCache;

			[ReadOnly]
			public int ClippingPolygonCacheBatchSize;

			public NativeArray<float3> ClippingPolygonCache;

			[WriteOnly]
			public NativeArray<int> ManifoldPointsCount;

			[WriteOnly]
			public NativeArray<ManifoldPointNative> Manifolds;

			[WriteOnly]
			public NativeArray<NarrowPhaseContactCacheNative> Cache;

			public void Execute(int index)
			{
			}
		}

		public const int MaxContactsCount = 4;

		public static readonly PhysicsManifoldDelegates.ManifoldBatchTestDelegate<HullHullManifoldTestInput> BatchTestDelegate;

		private static HullHullManifoldTestJob _job;

		public static void Test([In][IsReadOnly] ref Span<HullHullManifoldTestInput> inputs, [In][IsReadOnly] ref ManifoldSettings settings, [In][IsReadOnly] ref Span<NarrowPhaseContactCache> contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref Span<ManifoldTestOutputPointer> outputPointers, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
		}
	}
}
