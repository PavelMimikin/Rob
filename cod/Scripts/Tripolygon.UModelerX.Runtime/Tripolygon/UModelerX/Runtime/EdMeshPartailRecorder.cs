using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshPartailRecorder
	{
		public EdMesh edMesh;

		public HashSet<int> RecordVertexIndices;

		public HashSet<int> RecordEdgeIndices;

		public HashSet<int> RecordLoopIndices;

		public HashSet<int> RecordFaceIndices;

		public HashSet<int> RecordFaceHoleIndices;

		public HashSet<int> RecordUVIndices;

		public EdMeshPartailRecorder(EdMesh edMesh)
		{
		}

		public void SetVertex(int vertexID)
		{
		}

		public void SetEdge(int edgeID)
		{
		}

		public void SetUV(int uvID)
		{
		}

		public void SetLoop(int loopID)
		{
		}

		public void SetFace(int faceID)
		{
		}

		public void SetFaceHole(int faceHoleID)
		{
		}

		public void ExpandBackup()
		{
		}
	}
}
