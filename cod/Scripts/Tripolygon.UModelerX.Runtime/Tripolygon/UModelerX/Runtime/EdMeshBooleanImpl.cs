using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshBooleanImpl
	{
		private class FindVertexOnEdge
		{
			private readonly List<int> faces;

			private readonly List<Bounds> bounds;

			private readonly EdMesh mesh;

			private const float Epsilon = 1E-05f;

			public FindVertexOnEdge(EdMesh mesh)
			{
			}

			public bool FindEdgeVertex(Vector3 p1, Vector3 p2, List<Vector3> positions)
			{
				return false;
			}

			private bool IsPointOnSegment(Vector3 point, Vector3 p1, Vector3 p2)
			{
				return false;
			}
		}

		private class VertexMap
		{
			private readonly Dictionary<uint, int> head;

			private readonly List<Vector3> vertices;

			private readonly List<int> nextVertex;

			private readonly List<int> ids;

			private const float Epsilon = 0.001f;

			public bool TryGetValue(Vector3 v, out int id)
			{
				id = default(int);
				return false;
			}

			public void SetVertexID(int id, Vector3 v)
			{
			}

			private static uint Hash(Vector3 v)
			{
				return 0u;
			}

			private static uint Hash(Vector3Int v)
			{
				return 0u;
			}

			private static bool IsEqual(Vector3 va, Vector3 vb)
			{
				return false;
			}
		}

		private const float Epsilon = 0.0001f;

		public static EdMesh ResetForm(UModelerXEditableMesh modeler)
		{
			return null;
		}

		public static Vector3 ResetForms(UModelerXEditableMesh modelerA, UModelerXEditableMesh modelerB, out EdMesh modelerAMesh, out EdMesh modelerBMesh)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			modelerAMesh = null;
			modelerBMesh = null;
			return default(Vector3);
		}

		public static EdMesh Intersection(UModelerXEditableMesh modelerA, UModelerXEditableMesh modelerB, out List<Material> materials)
		{
			materials = null;
			return null;
		}

		public static EdMesh Union(UModelerXEditableMesh modelerA, UModelerXEditableMesh modelerB, out List<Material> materials)
		{
			materials = null;
			return null;
		}

		public static Vector3 ResetForm(EdMesh edMesh, UModelerXEditableMesh targetModeler, out EdMesh modelerAMesh, out EdMesh modelerBMesh)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			modelerAMesh = null;
			modelerBMesh = null;
			return default(Vector3);
		}

		public static EdMesh Union(UModelerXEditableMesh[] modelers, out List<Material> materials)
		{
			materials = null;
			return null;
		}

		public static EdMesh Difference(UModelerXEditableMesh modelerA, UModelerXEditableMesh modelerB, out List<Material> materials)
		{
			materials = null;
			return null;
		}

		public static BSPTree CreateBSPTree(EdMesh edMesh)
		{
			return null;
		}

		public static EdMesh ClipMesh(EdMesh sourceMesh, BSPTree bspTree, bool clipInner, bool flip, bool includeOnPolygon, HashSet<int> intersectFaces = null)
		{
			return null;
		}

		public static EdMesh Join(EdMesh m1, EdMesh m2, Dictionary<int, int> materialOffset, HashSet<int> intersectFace1, HashSet<int> intersectFace2)
		{
			return null;
		}

		private static void AddMeshData(EdMesh sourceMesh, EdMesh targetMesh, VertexMap vertexMap, Dictionary<int, int> uvMap, FindVertexOnEdge findVertexOnEdge, Dictionary<int, int> materialOffset, HashSet<int> intersectFace1, HashSet<int> intersectFaces)
		{
		}

		private static int CreateUV(EdMesh mesh, int uvId, EdMesh newMesh, Dictionary<int, int> table, int vidx)
		{
			return 0;
		}

		private static int CreateVertex(EdMesh mesh, int vertexId, EdMesh newMesh, Dictionary<int, int> table)
		{
			return 0;
		}

		private static void TransformVertex(EdMesh mesh, Matrix4x4 matrix)
		{
		}

		public static void Flip(EdMesh edMesh)
		{
		}

		public static Dictionary<int, int> JoinMaterial(List<Material> alreadyMaterials, List<Material> addMaterials)
		{
			return null;
		}

		public static void MeshUVCleaning(EdMesh edMesh)
		{
		}

		private static void CleanupMesh(EdMesh sourceMesh, EdMesh targetMesh, HashSet<int> intersectFaces)
		{
		}

		private static bool AddNewVertex(EdMesh sourceMesh, EdMesh targetMesh, Dictionary<int, int> vertexMap, Dictionary<int, int> uvMap, List<int> newVertexIDs, List<int> newUVIDs, bool unwrapChecker, EdLoopHelper loop, int index = -1)
		{
			return false;
		}

		private static bool TryMergeFace(IList<int> face1, IList<int> face2, out int v1, out int v2)
		{
			v1 = default(int);
			v2 = default(int);
			return false;
		}

		private static Vector3 CalcFaceNormal(EdMesh sourceMesh, int faceID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private static bool IsStraightLine(Vector3 p1, Vector3 p2, Vector3 p3)
		{
			return false;
		}
	}
}
