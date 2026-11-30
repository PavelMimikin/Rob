using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public struct EdMeshHelper
	{
		private readonly EdMesh edMesh;

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public EdMeshHelper(EdMesh inEdMesh)
		{
			edMesh = null;
		}

		public void FindAllLoops(int[] collectFaceIDs, out HashSet<int> faceUpdateList, out List<int> loopsList)
		{
			faceUpdateList = null;
			loopsList = null;
		}
	}
}
