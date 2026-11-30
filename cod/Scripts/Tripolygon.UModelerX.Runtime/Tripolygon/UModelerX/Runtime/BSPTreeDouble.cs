using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class BSPTreeDouble
	{
		private class Node
		{
			public Plane plane;

			public Node downNode;

			public Node upperNode;
		}

		private Node rootNode;

		private AABB boundBox;

		private const double Epsilon = 9.999999747378752E-05;

		private static Queue<List<int>> _temp;

		public AABB BoundBox
		{
			get
			{
				return default(AABB);
			}
		}

		public bool Intersects(AABB b)
		{
			return false;
		}

		public void Create(EdMesh edMesh)
		{
		}

		private static Vector3d GetVertices(EdMesh edMesh, int vertexID)
		{
			return default(Vector3d);
		}

		private static Vector3d GetVertices(EdMesh edMesh, List<Vector3d> vertices, int vertexID)
		{
			return default(Vector3d);
		}

		private Node CreateNode(EdMesh edMesh, List<Vector3d> vertices, List<int> polygons, int lv = 0)
		{
			return null;
		}

		private int Split(EdMesh edMesh, List<Vector3d> vertices, List<int> polygons, Plane plane, List<int> downNode, List<int> upperNode, int skipoffset)
		{
			return 0;
		}

		public bool ClipPolygon(List<Vector3> unityVertices, List<Vector2> unityUVs, List<int> polygons, bool clipInner, bool includeOnPolygon)
		{
			return false;
		}

		private static bool ClipRecur(Node node, List<Vector3d> vertices, List<Vector2d> uvs, List<int> polygon, int offset, bool clipInner, List<int> splitbuf, int vertexCount, bool includeOnPolygon, int level)
		{
			return false;
		}

		private static void CheckSplitedEdge(List<int> polygons, List<int> edge, List<int> splitbuf)
		{
		}

		private static bool IsOnline(int p, List<int> splitbuf, int e1, int e2)
		{
			return false;
		}

		private static bool MergeConvex(List<int> downNode, int offset, int count1, List<int> upperNode, int e1, int e2)
		{
			return false;
		}

		private static bool SlicePolygon(List<Vector3d> vertices, List<Vector2d> uvs, List<int> polygon, int offset, Plane plane, List<int> downNode, List<int> upperNode, List<int> splitbuff, List<int> edge, bool includeOnPolygon)
		{
			return false;
		}

		private static void EliminatePointOnLine(List<Vector3d> vertices, List<int> polygon, int vertexCount)
		{
		}

		private static bool TestOnLine(Vector3d v1, Vector3d v2, Vector3d p)
		{
			return false;
		}

		public static Vector3d AnyPlaneNormal(List<Vector3d> vertices, List<int> polygon, int offset, int count)
		{
			return default(Vector3d);
		}

		private static void WeldVertex(List<Vector3d> vertices, List<int> polygon, int vertexCount)
		{
		}

		private static bool IsEqual(Vector3d va, Vector3d vb)
		{
			return false;
		}

		private static void AddMissingPointOnEdge(List<Vector3d> vertices, List<int> polygons, int vertexCount)
		{
		}

		public static bool IsConvex(List<Vector3d> vertices, List<int> polygon, int offset, int count, bool rotatable = false)
		{
			return false;
		}

		private static bool IsMergedPolyonConvex(List<Vector3d> vertices, List<int> polygons, int offset, int count, int offset2, int count2, int matchoff1, int matchoff2, int matchcount)
		{
			return false;
		}

		private static bool MergePolygon(List<Vector3d> vertices, List<int> polygons, bool convexonly)
		{
			return false;
		}

		private static void RotateConvex(List<Vector3d> vertices, List<int> polygon, int offset, int count)
		{
		}

		private static void DecomposePolygon(List<Vector3d> vertices, List<int> polygons, Vector3d normal)
		{
		}

		private static int[] SplitPolygon(List<Vector3d> vertices, List<int> polygon, int offset, int count, Vector3d normal)
		{
			return null;
		}

		private static double VectorSign(Vector2d Vec, Vector2d A, Vector2d B)
		{
			return 0.0;
		}

		private static bool IsPointInTriangle(Vector2d TestPoint, Vector2d A, Vector2d B, Vector2d C)
		{
			return false;
		}

		private static bool IsPointOnLineSegment(Vector2d TestPoint, Vector2d A, Vector2d B)
		{
			return false;
		}

		private static bool IsCCW(Vector2d[] points, IList<int> PolyVerts, int AIndex, int BIndex, int CIndex)
		{
			return false;
		}

		private static bool IsEar(Vector3d[] point3d, IList<int> PolyVerts, int AIndex, int BIndex, int CIndex)
		{
			return false;
		}

		private static int[] DecomposePolygon(Vector3d[] points, bool ccw)
		{
			return null;
		}

		private static bool Contains(List<int> polygon, int offset, int count, int value)
		{
			return false;
		}

		private static bool FindEdge(List<int> polygons, int offset, int count, int offset2, int count2, ref int matchoff1, ref int matchoff2, ref int matchcount)
		{
			return false;
		}

		private static List<int> AllocTempList()
		{
			return null;
		}

		private static void ReleaseList(List<int> list)
		{
		}
	}
}
