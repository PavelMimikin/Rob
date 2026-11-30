using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests
{
	public static class BoxTerrainOdeManifoldTest
	{
		private struct TerrainVertexData
		{
			public bool Enabled;

			public bool State;

			public bool Used;

			public Vector3 Vertex;

			public int Index;

			public Vector3 NormalData;

			public int NormalCounter;
		}

		private struct TerrainEdgeData
		{
			public int VertexIndexA;

			public int VertexIndexB;

			public Vector3 NormalData;

			public int NormalCounter;
		}

		private struct TerrainTriangleData
		{
			public bool State;

			public int VertexIndexA;

			public int VertexIndexB;

			public int VertexIndexC;

			public int EdgeIndexAB;

			public int EdgeIndexBC;

			public int EdgeIndexCA;

			public bool IsADB;

			public float MaxAABB;

			public Vector3 PlaneNormal;

			public float PlaneDistance;
		}

		private struct TerrainPlaneData
		{
			public Vector3 Normal;

			public float Distance;

			public float MaxAABB;
		}

		private static TerrainVertexData[] _verticesData;

		private static TerrainEdgeData[] _edgesData;

		private static TerrainTriangleData[] _trianglesData;

		private static TerrainPlaneData[] _planesData;

		private static int[] _prevRowBottomEdgesIndices;

		private static int _localTerrainVerticesConcaveCandidatesCount;

		private static int[] _localTerrainVerticesConcaveCandidates;

		private static int[] _sortedPlanesIndices;

		private static readonly Dictionary<int, List<int>> _planesTriangles;

		private const float _eps = 0.0001f;

		private const float _pointOnTriangleEps = 0.1001f;

		public const int MaxContactsCount = 24;

		public static int Test([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 terrainPosition, float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, float[] terrainHeightData, byte[] surfaceTypeData, bool calculateSurfaceTypes, int maxc, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}

		private static bool IsPointOnTerrain([In][IsReadOnly] ref Vector3 a, [In][IsReadOnly] ref Vector3 b, [In][IsReadOnly] ref Vector3 c, [In][IsReadOnly] ref Vector3 point, bool isADB, float cellSizeX, float cellSizeZ)
		{
			return false;
		}
	}
}
