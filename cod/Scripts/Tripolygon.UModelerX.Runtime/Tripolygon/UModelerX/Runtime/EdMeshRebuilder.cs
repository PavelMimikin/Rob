using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshRebuilder
	{
		public EdMesh edMesh;

		public Dictionary<int, int> RebuildVertexIndices;

		public Dictionary<int, int> RebuildEdgeIndices;

		public Dictionary<int, int> RebuildLoopIndices;

		public Dictionary<int, int> RebuildFaceIndices;

		public Dictionary<int, int> RebuildFaceHoleIndices;

		public Dictionary<int, int> RebuildUVIndices;

		public EdMeshRebuilder(EdMesh edMesh)
		{
		}
	}
}
