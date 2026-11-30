using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class UVBoundaryTracker : UMXTracker
	{
		private HashSet<int> islandLoopIDs;

		public UVBoundaryTracker(EdMesh inEdMesh, int inUVID, int UVIslandID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}
	}
}
