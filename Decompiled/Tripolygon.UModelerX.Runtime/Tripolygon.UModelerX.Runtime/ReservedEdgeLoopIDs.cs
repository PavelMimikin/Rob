using System;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public struct ReservedEdgeLoopIDs
{
	public int[] edgeIDs = null;

	public int[] loopIDs = null;

	public ReservedEdgeLoopIDs(List<int> inEdgeIDs, List<int> inLoopIDs)
	{
	}

	public ReservedEdgeLoopIDs(int[] inEdgeIDs, int[] inLoopIDs)
	{
	}

	public ReservedEdgeLoopIDs(int num)
	{
	}

	public int GetEdgeID(int index)
	{
		return 0;
	}

	public int GetLoopID(int index)
	{
		return 0;
	}
}
