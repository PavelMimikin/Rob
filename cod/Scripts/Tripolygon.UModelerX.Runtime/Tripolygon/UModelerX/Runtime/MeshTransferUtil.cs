using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class MeshTransferUtil
	{
		public enum TransferElement
		{
			Vertex = 0,
			Edge = 1,
			Loop = 2,
			Face = 3
		}

		public enum TransferType
		{
			Nearest = 0,
			Interpolate = 1
		}

		public delegate void TransferVertex(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, int[] indices, Vector3 barycentric, ref EdVertexHelper targetVertex);

		public delegate void TransferLoop(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Color[] colors, BoneWeight[] boneWeights, int[] indices, Vector3 barycentric, ref EdLoopHelper targetLoop);

		public static void MeshTransfer(SkinnedMeshRenderer skinnedMeshRenderer, EdMesh targetEdMesh, Matrix4x4 targetTM, TransferVertex transferCallback, float range, bool IsRaycast)
		{
		}

		public static void MeshTransferFace(Matrix4x4 sourceToWorld, Mesh sourceMesh, EdMesh targetEdMesh, Matrix4x4 targetToWorld, TransferLoop transferCallback, float range, TransferType transferType)
		{
		}
	}
}
