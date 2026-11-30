using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class RecreateFaceData
	{
		public delegate void LoopCheckerDelegate(ref EdLoopHelper loop, ref List<int> loopIDs);

		public int FaceID;

		public List<int> FaceLoopIDs;

		public List<List<int>> FaceHoleLoopIDs;

		public LoopCheckerDelegate LoopChecker;

		public void CollectFaceData(EdMesh edMesh, int faceID)
		{
		}
	}
}
