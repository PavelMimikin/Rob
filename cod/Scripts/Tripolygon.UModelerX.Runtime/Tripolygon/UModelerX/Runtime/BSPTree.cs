using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class BSPTree
	{
		private class Node
		{
			public Plane plane;

			public Node downNode;

			public Node upperNode;
		}

		private Node rootNode;

		private AABB boundBox;

		private const float Epsilon = 0.0001f;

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

		private static Vector3 GetVertices(EdMesh edMesh, int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private static Vector3 GetVertices(EdMesh edMesh, List<Vector3> vertices, int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private Node CreateNode(EdMesh edMesh, List<Vector3> vertices, List<int> polygons, int lv = 0)
		{
			return null;
		}

		private int Split(EdMesh edMesh, List<Vector3> vertices, List<int> polygons, Plane plane, List<int> downNode, List<int> upperNode, int skipoffset)
		{
			return 0;
		}

		public bool ClipPolygon(List<Vector3> vertices, List<Vector2> uvs, List<int> polygons, bool clipInner, bool includeOnPolygon)
		{
			return false;
		}

		private static bool ClipRecur(Node node, List<Vector3> vertices, List<Vector2> uvs, List<int> polygon, int offset, bool clipInner, List<int> splitbuf, int vertexCount, bool includeOnPolygon, int level)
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

		private static bool SlicePolygon(List<Vector3> vertices, List<Vector2> uvs, List<int> polygon, int offset, Plane plane, List<int> downNode, List<int> upperNode, List<int> splitbuff, List<int> edge, bool includeOnPolygon)
		{
			return false;
		}

		private static void EliminatePointOnLine(List<Vector3> vertices, List<int> polygon, int vertexCount)
		{
		}

		private static bool TestOnLine(Vector3 v1, Vector3 v2, Vector3 p)
		{
			return false;
		}

		public static Vector3 AnyPlaneNormal(List<Vector3> vertices, List<int> polygon, int offset, int count)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private static void WeldVertex(List<Vector3> vertices, List<int> polygon, int vertexCount)
		{
		}

		private static bool IsEqual(Vector3 va, Vector3 vb)
		{
			return false;
		}

		private static void AddMissingPointOnEdge(List<Vector3> vertices, List<int> polygons, int vertexCount)
		{
		}

		public static bool IsConvex(List<Vector3> vertices, List<int> polygon, int offset, int count, bool rotatable = false)
		{
			return false;
		}

		private static bool IsMergedPolyonConvex(List<Vector3> vertices, List<int> polygons, int offset, int count, int offset2, int count2, int matchoff1, int matchoff2, int matchcount)
		{
			return false;
		}

		private static bool MergePolygon(List<Vector3> vertices, List<int> polygons, bool convexonly)
		{
			return false;
		}

		private static void RotateConvex(List<Vector3> vertices, List<int> polygon, int offset, int count)
		{
		}

		private static void DecomposePolygon(List<Vector3> vertices, List<int> polygons, Vector3 normal)
		{
		}

		private static int[] SplitPolygon(List<Vector3> vertices, List<int> polygon, int offset, int count, Vector3 normal)
		{
			return null;
		}

		private static float VectorSign(Vector2 Vec, Vector2 A, Vector2 B)
		{
			return 0f;
		}

		private static bool IsPointInTriangle(Vector2 TestPoint, Vector2 A, Vector2 B, Vector2 C)
		{
			return false;
		}

		private static bool IsPointOnLineSegment(Vector2 TestPoint, Vector2 A, Vector2 B)
		{
			return false;
		}

		private static bool IsCCW(Vector2[] points, IList<int> PolyVerts, int AIndex, int BIndex, int CIndex)
		{
			return false;
		}

		private static bool IsEar(Vector2[] points, IList<int> PolyVerts, int AIndex, int BIndex, int CIndex)
		{
			return false;
		}

		private static int[] DecomposePolygon(Vector2[] points, bool ccw)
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
