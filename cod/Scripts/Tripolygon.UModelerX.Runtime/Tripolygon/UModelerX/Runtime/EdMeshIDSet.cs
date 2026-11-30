using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdMeshIDSet : ISerializationCallbackReceiver
	{
		public HashSet<int> VertexIDSet;

		public HashSet<int> EdgeIDSet;

		public HashSet<int> LoopIDSet;

		public HashSet<int> FaceIDSet;

		public HashSet<int> FaceHoleIDSet;

		public HashSet<int> UVIDSet;

		private EdMesh edMesh;

		public int[] serializedVertexIDSet;

		public int[] serializedEdgeIDSet;

		public int[] serializedLoopIDSet;

		public int[] serializedFaceIDSet;

		public int[] serializedFaceHoleIDSet;

		public int[] serializedUVIDSet;

		public bool HasID
		{
			get
			{
				return false;
			}
		}

		public void Clear()
		{
		}

		public void KillElement(EdMesh edMesh)
		{
		}

		private void KillVertices(IEnumerable<int> inVertexIDs)
		{
		}

		private void KillUVs(IEnumerable<int> inUVIDs)
		{
		}

		private void KillEdges(IEnumerable<int> inEdgeIDs)
		{
		}

		private void KillLoops(IEnumerable<int> inLoopIDs)
		{
		}

		private void KillHolesInFace(IEnumerable<int> inFaceHoleIDs)
		{
		}

		private void KillFaces(IEnumerable<int> inFaceIDs)
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
