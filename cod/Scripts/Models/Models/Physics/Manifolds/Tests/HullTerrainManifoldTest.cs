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
using Models.Physics.Utils.Terrain;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests
{
	public static class HullTerrainManifoldTest
	{
		[BurstCompile]
		private struct HullTerrainTriangleManifoldTestJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<TerrainOverlapsQueryTriangle> Triangles;

			[ReadOnly]
			public NativeArray<float> TrianglesEdgeAngles;

			[ReadOnly]
			public HullShapeData Hull1;

			[ReadOnly]
			public byte SurfaceType1;

			[ReadOnly]
			public float4x4 TransformMatrix1;

			[ReadOnly]
			public float4x4 TransformMatrix2;

			public NativeArray<float3> TrianglesFacePolygonVerticesCache;

			public NativeArray<float3> TrianglesClippingPolygonCache;

			[WriteOnly]
			public NativeArray<ManifoldPointNative> TrianglesManifolds;

			[WriteOnly]
			public NativeArray<int> TrianglesManifoldPointsCount;

			public void Execute(int index)
			{
			}
		}

		private static readonly TerrainOverlapsQueryResult _queryResult;

		private static HullTerrainTriangleManifoldTestJob _job;

		private const int MaxTriangleCount = 24;

		private const int MaxTriangleContactsCount = 4;

		public const int MaxContactsCount = 96;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<HullTerrainManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref HullTerrainManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData, float[] edgeAnglesData, bool calculateSurfaceTypes, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static int ProcessTriangle(int index, [In][IsReadOnly] ref NativeArray<TerrainOverlapsQueryTriangle> triangles, [In][IsReadOnly] ref NativeArray<float> trianglesEdgeAngles, [In][IsReadOnly] ref HullShapeData hull1, byte surfaceType1, [In][IsReadOnly] ref float4x4 transformMatrix1, [In][IsReadOnly] ref float4x4 invTransformMatrix1, [In][IsReadOnly] ref float4x4 transformMatrix2, [In][IsReadOnly] ref float4x4 invTransformMatrix2, [In][IsReadOnly] ref float4x4 t1to2, [In][IsReadOnly] ref float4x4 t2to1, [In][IsReadOnly] ref NativeArray<float3> trianglesFacePolygonVerticesCache, [In][IsReadOnly] ref NativeArray<float3> trianglesClippingPolygonCache, [In][IsReadOnly] ref NativeArray<ManifoldPointNative> trianglesManifolds)
		{
			return 0;
		}
	}
}
