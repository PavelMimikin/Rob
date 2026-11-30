using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class VertexToLoopWalker
	{
		protected readonly EdMesh edMesh;

		protected int vertexID;

		protected int CurrentLoop;

		protected int loopID;

		protected int edgeID;

		protected int CurrentEdgeID;

		protected HashSet<int> checkLoopHash;

		protected HashSet<int> checkEdgeHash;

		public int Current
		{
			get
			{
				return 0;
			}
		}

		public VertexToLoopWalker(EdMesh inEdMesh)
		{
		}

		public VertexToLoopWalker(EdMesh inEdMesh, int inVertexID)
		{
		}

		public void SetVertexID(int inVertexID)
		{
		}

		public bool MoveNextGetLoop(out int currentLoopID)
		{
			currentLoopID = default(int);
			return false;
		}

		public bool MoveNextGetUV(int uvChannel, out int currentUV)
		{
			currentUV = default(int);
			return false;
		}

		public bool MoveNextGetFace(out int currentFace)
		{
			currentFace = default(int);
			return false;
		}

		protected bool StepNext()
		{
			return false;
		}

		private bool EdgeNext()
		{
			return false;
		}

		private bool LoopNext()
		{
			return false;
		}
	}
}
