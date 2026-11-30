using System;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct ReservedEdgeLoopIDs
	{
		public int[] edgeIDs;

		public int[] loopIDs;

		public ReservedEdgeLoopIDs(List<int> inEdgeIDs, List<int> inLoopIDs)
		{
			edgeIDs = null;
			loopIDs = null;
		}

		public ReservedEdgeLoopIDs(int[] inEdgeIDs, int[] inLoopIDs)
		{
			edgeIDs = null;
			loopIDs = null;
		}

		public ReservedEdgeLoopIDs(int num)
		{
			edgeIDs = null;
			loopIDs = null;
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
}
