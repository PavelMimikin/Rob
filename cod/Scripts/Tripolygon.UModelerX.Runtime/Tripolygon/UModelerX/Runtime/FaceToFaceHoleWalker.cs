using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceToFaceHoleWalker
	{
		protected EdMesh edMesh;

		protected int faceID;

		protected int holeID;

		protected int CurrentHole;

		private HashSet<int> checkHoleHash;

		public int Current
		{
			get
			{
				return 0;
			}
		}

		public FaceToFaceHoleWalker(EdMesh inEdMesh)
		{
		}

		public void SetFaceID(int inFaceID)
		{
		}

		private void Reset()
		{
		}

		public bool MoveNextGetHole(out int currentHole)
		{
			currentHole = default(int);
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
