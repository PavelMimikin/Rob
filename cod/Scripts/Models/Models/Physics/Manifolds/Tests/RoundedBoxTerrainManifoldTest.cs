using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.EPAData;
using Models.MathUtils.GJKData;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.Manifolds.Data.TestsInput;
using Models.Physics.Manifolds.Types;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests
{
	public static class RoundedBoxTerrainManifoldTest
	{
		private struct TerrainVertexData
		{
			public Vector3 Vertex;

			public int Index;

			public bool Enabled;
		}

		private struct TerrainEdgeData
		{
			public int VertexLocalIndexA;

			public int VertexLocalIndexB;

			public bool Enabled;
		}

		private struct TerrainTriangleData
		{
			public int VertexLocalIndexA;

			public int VertexLocalIndexB;

			public int VertexLocalIndexC;

			public int EdgeIndexAB;

			public int EdgeIndexBC;

			public int EdgeIndexCA;

			public bool Enabled;
		}

		private struct TerrainDelayedContactData
		{
			public int TriangleLocalIndex;

			public int FeatureIndex;

			public bool IsVertexFeature;

			public Vector3 WorldPositionOnA;

			public Vector3 WorldPositionOnB;

			public Vector3 WorldNormalOnB;

			public float Distance;
		}

		private static GJKSimplexData _gjkSimplexData;

		private static EPAResultData _epaResultData;

		private static EPACacheData _epaCacheData;

		private const int _gjkMaxIterations = 15;

		private const int _epaMaxIterations = 15;

		private const int _polygon1Length = 8;

		private const int _polygon2Length = 3;

		private static readonly float3[] _polygon1;

		private static readonly float3[] _polygon2;

		private static TerrainVertexData[] _localTerrainVertices;

		private static TerrainEdgeData[] _localTerrainEdges;

		private static TerrainTriangleData[] _localTerrainTriangles;

		private static TerrainDelayedContactData[] _delayedContacts;

		private const float _vectorUpPlaneEps = 0.0001f;

		public const int MaxContactsCount = 24;

		public static readonly PhysicsManifoldDelegates.ManifoldTestDelegate<RoundedBoxTerrainManifoldTestInput> TestDelegate;

		private static int Test([In][IsReadOnly] ref RoundedBoxTerrainManifoldTestInput input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory)
		{
			return 0;
		}

		public static int Test([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, float width1, float height1, float length1, float roundRadius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] terrainSurfaceTypeData, bool calculateSurfaceTypes, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static int CalculateTrianglesIndicesThatContainsVertex(int vertexIndex, int terrainLocalAreaVerticesCountX, int terrainLocalAreaVerticesCount, int terrainLocalAreaCellsCountX, Span<int> trianglesIndicesResult)
		{
			return 0;
		}

		private static int CalculateTrianglesIndicesThatContainsEdge(int edgeIndex, int terrainLocalAreaCellsCountX, int terrainLocalAreaCellsCount, int rightTopDiagonalEdgesEndPtr, int bottomEdgesEndPtr, Span<int> trianglesIndicesResult)
		{
			return 0;
		}
	}
}
