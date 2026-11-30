namespace Tripolygon.UModelerX.Runtime
{
	public class EdgeGrowTracker : UMXTracker
	{
		private int currentVertexID;

		public EdgeGrowTracker(EdMesh inEdMesh, int inEdgeID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}
	}
}
