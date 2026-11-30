using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class BackupEdgeToLoopWalker
	{
		protected readonly EdMeshShelf edMeshShelf;

		protected int CurrentLoop;

		public int edgeID;

		public int loopID;

		private HashSet<int> checkLoopHash;

		public int Current
		{
			get
			{
				return 0;
			}
		}

		public BackupEdgeToLoopWalker(EdMeshShelf inEdMeshShelf)
		{
		}

		public void SetEdgeID(int inEdgeID)
		{
		}

		private void Reset()
		{
		}

		public bool MoveNextGetLoop(out int currentLoop)
		{
			currentLoop = default(int);
			return false;
		}

		public bool MoveNextGetVertex(out int currentVertex)
		{
			currentVertex = default(int);
			return false;
		}

		public bool MoveNextGetUV(int uvChannel, out int currentUV)
		{
			currentUV = default(int);
			return false;
		}

		internal bool MoveNextGetFace(out int faceID)
		{
			faceID = default(int);
			return false;
		}

		public bool CheckNext()
		{
			return false;
		}

		protected bool StepNext()
		{
			return false;
		}
	}
}
