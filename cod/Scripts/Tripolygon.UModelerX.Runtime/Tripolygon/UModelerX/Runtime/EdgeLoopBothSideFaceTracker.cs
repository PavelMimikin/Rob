namespace Tripolygon.UModelerX.Runtime
{
	public class EdgeLoopBothSideFaceTracker : UMXTracker
	{
		private int lastVID;

		private readonly int hubFaceID;

		private byte stepDir;

		public EdgeLoopBothSideFaceTracker(EdMesh inEdMesh, int inEdgeID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}

		private bool CanStepNext(int inLastVID)
		{
			return false;
		}
	}
}
