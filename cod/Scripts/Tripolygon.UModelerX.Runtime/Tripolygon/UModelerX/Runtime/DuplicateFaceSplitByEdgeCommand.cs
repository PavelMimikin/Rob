using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class DuplicateFaceSplitByEdgeCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		public bool IsUnwrapped;

		public List<Vector3> Face0VertexPoses;

		public List<Vector2> Face0UVs;

		private List<int> KillEdgeIDs;

		public int NewFaceID;

		[field: SerializeField]
		public int FaceID { get; set; }

		[field: SerializeField]
		public int Vertex0ID { get; set; }

		[field: SerializeField]
		public int Vertex1ID { get; set; }

		[field: SerializeField]
		public List<int> VertexIDs { get; set; }

		void IEdMeshShelfExecutor.InitailizeShelf()
		{
		}

		void IEdMeshShelfExecutor.KillElement()
		{
		}

		void IEdMeshShelfExecutor.CreateElement()
		{
		}

		void IEdMeshShelfExecutor.ModifyElement()
		{
		}

		private void InitailizeShelf()
		{
		}

		private void KillElement()
		{
		}

		private void CreateElement()
		{
		}

		public static bool Check(EdMesh edMesh, int inFaceID, int inVertex0ID, int inVertex1ID, List<int> vertexIDs)
		{
			return false;
		}

		public void Assign(int inFaceID, int inVertex0ID, int inVertex1ID, List<int> vertexIDs)
		{
		}
	}
}
