using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator
{
	public class TriangulatorClassic
	{
		public class FloatIntComparer : IComparer<KeyValuePair<float, int>>
		{
			public int Compare(KeyValuePair<float, int> x, KeyValuePair<float, int> y)
			{
				return 0;
			}
		}

		public enum EDirection
		{
			Right = 0,
			Left = 1,
			Up = 2,
			Down = 3,
			Other = 4
		}

		private enum EPointType
		{
			Start = 0,
			End = 1,
			Regular = 2,
			Split = 3,
			Merge = 4,
			Invalid = 5
		}

		private class Point
		{
			public Vector2 pos;

			public int loopID;

			public Vector3 loopPos;

			public Point next;

			public Point prev;

			public EPointType type;

			public EDirection interiorDir;

			public EDirection whichSideInMonotone;

			public bool IsCCW()
			{
				return false;
			}

			public bool IsCW()
			{
				return false;
			}

			public void Clear()
			{
			}

			public bool IsCCW(Point p0, Point p1, Point p2)
			{
				return false;
			}

			public bool IsCW(Point p0, Point p1, Point p2)
			{
				return false;
			}
		}

		private class PointPair
		{
			public Point p0;

			public Point p1;

			public PointPair()
			{
			}

			public PointPair(Point _p0, Point _p1)
			{
			}

			public PointPair Clone()
			{
				return null;
			}

			public PointPair Swap()
			{
				return null;
			}
		}

		private EdFaceHelper face;

		[TupleElementNames(new string[] { "loopID", "pos", "uv" })]
		private List<List<ValueTuple<int, Vector3, Vector2>>> loopsLists;

		private List<int> nGonTriangles;

		private List<Point> points_;

		private Queue<Point> pointsQueue_;

		public CachedMesh mesh;

		public bool Triangulate(ref EdFaceHelper polygon, List<int> nGonTriangles)
		{
			return false;
		}

		private void Init()
		{
		}

		private void TriangulateConcave()
		{
		}

		private Quaternion FindBestRotQuaternion()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}

		private void InitializePoints()
		{
		}

		private List<List<Point>> BreakDownToMonotones()
		{
			return null;
		}

		private void InitializeSortedDict(out SortedDictionary<KeyValuePair<float, int>, Point> out_sorted_points)
		{
			out_sorted_points = null;
		}

		private EPointType GetHelperType(Dictionary<Point, Point> helpers, Point helper)
		{
			return EPointType.Start;
		}

		private void AddDiagonal(HashSet<KeyValuePair<Point, Point>> diagonal_set, Point p0, Point p1)
		{
		}

		private Point FindDirectLeftEdge(HashSet<Point> edge_search_tree, Point point)
		{
			return null;
		}

		private List<List<Point>> FindMonotoneLoops(HashSet<KeyValuePair<Point, Point>> diagonal_set)
		{
			return null;
		}

		private bool IsConvex(List<Point> points)
		{
			return false;
		}

		private bool IsCCW(Point p0, Point p1, Point p2)
		{
			return false;
		}

		private bool IsCCW(Point point)
		{
			return false;
		}

		private bool IsCW(Point p0, Point p1, Point p2)
		{
			return false;
		}

		private bool IsCW(Point point)
		{
			return false;
		}

		private float Cosine(Point p0, Point p1, Point p2)
		{
			return 0f;
		}

		private void TriangulateConvexMonotone(List<Point> monotone, CachedMesh mesh)
		{
		}

		private void TriangulateConcaveMonotone(List<Point> monotone, CachedMesh mesh)
		{
		}

		private bool SortMonotonPoints(List<Point> monotone, out SortedDictionary<KeyValuePair<float, int>, int> sorted_points)
		{
			sorted_points = null;
			return false;
		}

		private void MarkPointTypes(Point start_point)
		{
		}

		private void AddFace(Point p0, Point p1, Point p2, List<Point> monotone, CachedMesh mesh)
		{
		}

		private bool IsDegenerated(Point p0, Point p1, Point p2)
		{
			return false;
		}

		private bool SolveTJunctionsInTriangle(Point p0, Point p1, Point p2, List<Point> monotone, CachedMesh mesh)
		{
			return false;
		}

		private Point FindNextPoint(Point p, List<Point> points)
		{
			return null;
		}

		private bool IsInsideEdge(PointPair point_edge, Point p)
		{
			return false;
		}

		private void AddTriangle(Point p0, Point p1, Point p2, CachedMesh mesh)
		{
		}

		private bool IsInside(BSPTree2D bspTree, List<Point> monotone, int i0, int i1)
		{
			return false;
		}

		private BSPTree2D BuildBSPTree2D(List<Point> points)
		{
			return null;
		}
	}
}
