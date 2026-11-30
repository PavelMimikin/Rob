namespace Tripolygon.UModelerX.Runtime
{
	public class VertexGrowTracker : UMXTracker
	{
		private int currentDiskEdgeID;

		private readonly int initEdgeID;

		private bool cycled;

		public VertexGrowTracker(EdMesh inEdMesh, int inVertexID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}
	}
}
