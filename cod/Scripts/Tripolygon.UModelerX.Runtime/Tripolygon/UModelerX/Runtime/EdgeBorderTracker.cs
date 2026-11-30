using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdgeBorderTracker : UMXTracker
	{
		private int edgeV0ID;

		private int edgeV1ID;

		private int lastVID;

		private int searchStepIndex;

		private HashSet<int> edgeIDs;

		public EdgeBorderTracker(EdMesh inEdMesh, int inEdgeID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}
	}
}
