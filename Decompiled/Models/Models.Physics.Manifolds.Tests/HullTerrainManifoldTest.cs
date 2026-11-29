using System;
using System.Numerics;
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

namespace Models.Physics.Manifolds.Tests;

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

	private static int Test(in HullTerrainManifoldTestInput input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory)
	{
		return 0;
	}

	public static int Test(in Vector3 position1, in Quaternion orientation1, in HullShapeData hull1, byte surfaceType1, in Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData, float[] edgeAnglesData, bool calculateSurfaceTypes, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}

	private static int ProcessTriangle(int index, in NativeArray<TerrainOverlapsQueryTriangle> triangles, in NativeArray<float> trianglesEdgeAngles, in HullShapeData hull1, byte surfaceType1, in float4x4 transformMatrix1, in float4x4 invTransformMatrix1, in float4x4 transformMatrix2, in float4x4 invTransformMatrix2, in float4x4 t1to2, in float4x4 t2to1, in NativeArray<float3> trianglesFacePolygonVerticesCache, in NativeArray<float3> trianglesClippingPolygonCache, in NativeArray<ManifoldPointNative> trianglesManifolds)
	{
		return 0;
	}
}
