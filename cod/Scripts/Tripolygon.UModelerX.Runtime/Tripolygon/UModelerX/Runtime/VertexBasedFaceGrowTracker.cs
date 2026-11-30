using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class VertexBasedFaceGrowTracker : UMXTracker
	{
		private Queue<int> que;

		private HashSet<int> set;

		private int initVertexID;

		private int currentVertexID;

		private int currentLoopID;

		public VertexBasedFaceGrowTracker(EdMesh inEdMesh, int inFaceID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}
	}
}
