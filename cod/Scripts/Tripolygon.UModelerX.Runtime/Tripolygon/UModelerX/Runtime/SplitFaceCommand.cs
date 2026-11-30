using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SplitFaceCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		public List<int> Face0VertexIDs;

		public List<int> Face1VertexIDs;

		public List<int> Face0UVIDs;

		public List<int> Face1UVIDs;

		[TupleElementNames(new string[] { "uvChannel", "uvIDs" })]
		public List<ValueTuple<int, List<int>>> Face0MultiUVIDs;

		[TupleElementNames(new string[] { "uvChannel", "uvIDs" })]
		public List<ValueTuple<int, List<int>>> Face1MultiUVIDs;

		[field: SerializeField]
		public int FaceID { get; set; }

		[field: SerializeField]
		public int Vertex0ID { get; set; }

		[field: SerializeField]
		public int Vertex1ID { get; set; }

		[field: SerializeField]
		public List<int> SplitFaces { get; private set; }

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

		public bool Check(EdMesh edMesh, int inFaceID, int inVertex0ID, int inVertex1ID)
		{
			return false;
		}

		public void Assign(int inFaceID, int inVertex0ID, int inVertex1ID)
		{
		}
	}
}
