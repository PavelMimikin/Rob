using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class VertexToEdgeWalker
	{
		protected readonly EdMesh edMesh;

		protected int vertexID;

		protected int currentEdgeID;

		protected int edgeID;

		protected HashSet<int> checkEdgeHash;

		public VertexToEdgeWalker(EdMesh inEdMesh)
		{
		}

		public bool MoveNext(out int currentEdge)
		{
			currentEdge = default(int);
			return false;
		}

		public void SetVertexID(int inVertexID)
		{
		}

		protected bool StepNext()
		{
			return false;
		}
	}
}
