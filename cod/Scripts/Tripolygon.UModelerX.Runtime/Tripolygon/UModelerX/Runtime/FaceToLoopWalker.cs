using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceToLoopWalker
	{
		protected EdMesh edMesh;

		protected int faceID;

		protected int CurrentLoop;

		private HashSet<int> checkLoopHash;

		public int Current
		{
			get
			{
				return 0;
			}
		}

		public FaceToLoopWalker(EdMesh inEdMesh)
		{
		}

		public void SetFaceID(int inFaceID, bool IsReverse = false)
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

		private string CurrentErrorData()
		{
			return null;
		}

		private bool CheckNext()
		{
			return false;
		}

		private bool StepNext()
		{
			return false;
		}
	}
}
