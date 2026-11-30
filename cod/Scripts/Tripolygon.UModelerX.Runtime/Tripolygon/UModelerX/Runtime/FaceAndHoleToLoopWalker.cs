using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceAndHoleToLoopWalker
	{
		protected EdMesh edMesh;

		protected int faceID;

		protected int holeID;

		protected int loopID;

		protected int CurrentLoop;

		private HashSet<int> checkLoopHash;

		private HashSet<int> checkHoleHash;

		public int Current
		{
			get
			{
				return 0;
			}
		}

		public FaceAndHoleToLoopWalker(EdMesh inEdMesh)
		{
		}

		public void SetFaceID(int inFaceID)
		{
		}

		public bool MoveNextGetLoop(out int currentLoop)
		{
			currentLoop = default(int);
			return false;
		}

		public bool MoveNextGetEdge(out int currentEdge)
		{
			currentEdge = default(int);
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
