using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime;

public struct EdMeshHelper
{
	private readonly EdMesh edMesh = null;

	public EdMesh GetEdMesh()
	{
		return null;
	}

	public EdMeshHelper(EdMesh inEdMesh)
	{
	}

	public void FindAllLoops(int[] collectFaceIDs, out HashSet<int> faceUpdateList, out List<int> loopsList)
	{
		faceUpdateList = null;
		loopsList = null;
	}
}
