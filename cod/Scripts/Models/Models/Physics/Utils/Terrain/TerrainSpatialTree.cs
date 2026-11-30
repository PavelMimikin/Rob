using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Utils.Terrain.SpatialTreeQuery;

namespace Models.Physics.Utils.Terrain
{
	public static class TerrainSpatialTree
	{
		private static TerrainSpatialTreeRaycastQuery _raycastQuery;

		private static TerrainSpatialTreeOverlapsQuery _overlapsQuery;

		private static readonly Vector3[] _vector3Memory;

		private static readonly int[] _intMemory;

		private const int _nodeDataCount = 2;

		private const int _minHeightDataOffset = 0;

		private const int _maxHeightDataOffset = 1;

		private const float _aabbExtension = 0.01f;

		public static float[] Build(int verticesCountX, int verticesCountZ, float[] heightData)
		{
			return null;
		}

		private static void BuildTerrainSpatialTree(float[] tree, int treeNodeIndex, int startX, int countX, int startZ, int countZ, int verticesCountX, float[] heightData)
		{
		}

		public static void RaycastQuery(float[] tree, [In][IsReadOnly] ref Vector3 rayFrom, [In][IsReadOnly] ref Vector3 rayDirection, float rayLength, [In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, TerrainSpatialTreeQueryResult result)
		{
		}

		public static void OverlapsQuery(float[] tree, [In][IsReadOnly] ref Vector3 overlapsMin, [In][IsReadOnly] ref Vector3 overlapsMax, [In][IsReadOnly] ref Vector3 position, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float[] heightData, byte[] surfaceTypeData, TerrainSpatialTreeQueryResult result)
		{
		}

		private static void Query(float[] tree, ITerrainSpatialTreeQuery query, [In][IsReadOnly] ref Vector3 startPosition, float cellSizeX, float cellSizeZ, int verticesCountX, float[] heightData, byte[] surfaceTypeData, int treeNodeIndex, int startX, int countX, int startZ, int countZ, TerrainSpatialTreeQueryResult result)
		{
		}

		private static void QueryLeaf([In][IsReadOnly] ref Span<Vector3> leafPoints, [In][IsReadOnly] ref Span<int> leafPointsIndices, [In][IsReadOnly] ref Span<int> leafTriangles, int trianglesCount, ITerrainSpatialTreeQuery query, TerrainSpatialTreeQueryResult result)
		{
		}
	}
}
