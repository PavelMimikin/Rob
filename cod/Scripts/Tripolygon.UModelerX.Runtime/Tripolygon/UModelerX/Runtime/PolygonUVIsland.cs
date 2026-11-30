using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class PolygonUVIsland
	{
		public struct HoleData
		{
			public Vector2[] points;

			public Vector2 min;

			public Vector2 max;

			public float area;

			public Vector2 center;

			public float usedArea;

			public HoleData(Vector2[] pts)
			{
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				points = null;
				min = default(Vector2);
				max = default(Vector2);
				area = 0f;
				center = default(Vector2);
				usedArea = 0f;
			}
		}

		private struct RotatedData
		{
			public Vector2[] poly;

			public Vector2[] outerOutline;

			public List<HoleData> holes;

			public Vector2 min;

			public Vector2 max;
		}

		private struct CollisionGrid
		{
			public List<int>[,] grid;

			public float cellSize;

			public int dimX;

			public int dimY;

			public CollisionGrid(float maxX, float maxY, float cellSize)
			{
				grid = null;
				this.cellSize = 0f;
				dimX = 0;
				dimY = 0;
			}

			public void Add(int index, Vector2 min, Vector2 max, float padding)
			{
			}

			public void GetNearbyIndices(Vector2 min, Vector2 max, float padding, HashSet<int> result)
			{
			}
		}

		private const float HoleUsageThreshold = 0.95f;

		private const float LargeHoleThreshold = 0.005f;

		private const int HoleGridDimension = 6;

		private const float DefaultCellSize = 0.2f;

		public Vector2[] originalUVs;

		public int[] uvIDs;

		public Vector2[] polygon;

		public Vector2[] outerOutline;

		public List<HoleData> holes;

		public float islandArea;

		public Vector2[] packedUVs;

		public Vector2 positionOffset;

		public float rotation;

		public float localScaleFactor;

		public float padding;

		public float bestAngle;

		private RotatedData[] rotatedCache;

		private Vector2[] transformedBuffer;

		public PolygonUVIsland(int[] uvIDs, Vector2[] uvs, Vector2[][] outlines = null)
		{
		}

		private Vector2Int GetSpatialKey(Vector2 v, float cellSize)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		private Vector2[] ExtractConvexHull(Vector2[] points)
		{
			return null;
		}

		private int Orientation(Vector2 p, Vector2 q, Vector2 r)
		{
			return 0;
		}

		public Vector2[] GetTransformedPolygon(Vector2 offset, float rotationDegrees, float scaleFactor = 1f)
		{
			return null;
		}

		public static bool PolygonsOverlap(Vector2[] polyA, Vector2[] polyB, float padding)
		{
			return false;
		}

		private static bool HasSeparatingAxis(Vector2[] a, Vector2[] b, float padding)
		{
			return false;
		}

		private static void ProjectPolygon(Vector2[] poly, Vector2 axis, out float min, out float max)
		{
			min = default(float);
			max = default(float);
		}

		public static bool IsPointInPolygon(Vector2 p, Vector2[] polygon)
		{
			return false;
		}

		public static bool IsPolygonInsideHole(Vector2[] poly, Vector2[] hole, float padding)
		{
			return false;
		}

		private static bool SegmentsIntersectRobust(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
		{
			return false;
		}

		private bool TryPlaceInHoles(List<PolygonUVIsland> collisionIslands, [TupleElementNames(new string[] { "poly", "outer", "holes", "min", "max" })] List<ValueTuple<Vector2[], Vector2[], List<HoleData>, Vector2, Vector2>> collisionData, CollisionGrid spatialGrid, out Vector2 bestPos, out float bestRot)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			bestPos = default(Vector2);
			bestRot = default(float);
			return false;
		}

		public bool TryPlaceBestFit(List<PolygonUVIsland> collisionIslands, float progress = 0f, float step = 0.02f, float maxX = 1f, float maxY = 1f, bool useHoles = true)
		{
			return false;
		}

		private float GetRotationForMinAABB(Vector2[] polygon)
		{
			return 0f;
		}

		public Vector2[] ApplyTransformToUVs(Vector2[] uvs, Vector2 offset, float rotationDegrees, float scaleFactor = 1f)
		{
			return null;
		}
	}
}
