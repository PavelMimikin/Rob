using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshIteratorCache
	{
		private EdMesh edMesh;

		private EdIteratorCache vertexUVIter;

		private EdIteratorCache vertexEdgeIter;

		private EdIteratorCache vertexLoopIter;

		private EdIteratorCache edgeLoopIter;

		private EdIteratorCache faceLoopIter;

		private EdIteratorCache faceFaceHoleIter;

		private EdIteratorCache faceHoleLoopIter;

		private EdIteratorCache uvLoopIter;

		public void SetEdMesh(EdMesh edMesh)
		{
		}

		public void Clear()
		{
		}

		public void ResetCache()
		{
		}

		public List<int> VertexLoopCollect(int vertexID)
		{
			return null;
		}
	}
}
