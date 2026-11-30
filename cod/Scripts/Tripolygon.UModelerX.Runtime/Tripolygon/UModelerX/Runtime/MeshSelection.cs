using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class MeshSelection
	{
		private class SpanBlock
		{
			public float y1;

			public float y2;

			public float x1;

			public float x2;

			public float x3;

			public float x4;

			public float lefta;

			public float leftb;

			public float leftc;

			public float righta;

			public float rightb;

			public float rightc;

			public Rect bound;
		}

		private Mesh mesh;

		private EdMesh edMesh;

		private int materialIndex;

		private Vector3[] vertices;

		private Vector2[] uvs;

		private Vector2[] uvs2;

		private Rect[] uvBounds;

		private TextureMaskArray faceBitMask;

		private static float[] _d;

		private static Vector2[] _v1;

		public MeshSelection(EdMesh mesh, int materialIndex)
		{
		}

		public MeshSelection(Mesh mesh, int materialIndex)
		{
		}

		public void Dispose()
		{
		}

		private void CreateMesh(EdMesh edMesh, int materialIndex)
		{
		}

		private void AddFaceToMesh(EdFaceHelper face, int faceID, List<Vector3> vertices, List<Vector2> uvs, List<Vector2> uvs2, List<int> triangles)
		{
		}

		private void CreateMesh(Mesh mesh, int materialIndex)
		{
		}

		private void UpdateMesh(Vector3[] vertices, Vector2[] uvs, Vector2[] uvs2, int[] triangles)
		{
		}

		private static bool OverlapTest(Rect rect, Vector2[] v, int offset, int count, int step = 0)
		{
			return false;
		}

		private static bool Contains(Rect body, Rect child)
		{
			return false;
		}

		private static Vector2 Right(Vector2 v)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private SpanBlock[] SplitPolygon(Vector2[] points)
		{
			return null;
		}

		private static SpanBlock CreateSpanBlock(float y1, float y2, float x1, float x2, float x3, float x4)
		{
			return null;
		}

		private static List<float> DivideSegmentY(Vector2[] points)
		{
			return null;
		}

		private static float Distance(float a, float b, float c, Vector2 p)
		{
			return 0f;
		}

		private static bool OverlapTest(SpanBlock span, Vector2[] v, int offset, int count, int step = 0)
		{
			return false;
		}

		private static bool OverlapTest(SpanBlock[] span, Rect bound, Vector2[] v, int offset, int count)
		{
			return false;
		}

		public byte[] GatherPolygon(Rect selectionRect, Vector2[] selectionPoints)
		{
			return null;
		}

		public byte[] GatherIslandPolygon(Rect selectionRect, bool isIsolated)
		{
			return null;
		}

		public byte[] GatherIslandPolygon(Rect selectionRect, Matrix4x4 transformMatrix, bool isIsolated, int[] filteredFaces, bool isFrontOnly)
		{
			return null;
		}

		private byte[] GatherIslandPolygon(HashSet<int> selectedFaceIDs)
		{
			return null;
		}

		private byte[] GatherPolygon(HashSet<int> faceIDs)
		{
			return null;
		}

		private byte[] GatherIsolatePolygon(HashSet<int> isolateSelectedFaceIDs)
		{
			return null;
		}

		public byte[] GatherPolygon(int[] faceList)
		{
			return null;
		}

		public void BakePolygonMaskTexture(byte[] polygonList)
		{
		}

		private static Vector2 Projection(Vector3 vertex, Matrix4x4 projectionMatrix)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public byte[] GatherPolygon(Rect selectionRect, Matrix4x4 projectionMatrix, Vector2[] selectionPoints, int[] filteredFaces, bool isPolygonMode)
		{
			return null;
		}

		public void DrawColor(RenderTexture target, Color color)
		{
		}

		public void EraseColor(RenderTexture target)
		{
		}
	}
}
