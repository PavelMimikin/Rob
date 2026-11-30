namespace Tripolygon.UModelerX.Runtime
{
	public class EdgeLoopTracker : UMXTracker
	{
		private int lastVID;

		private readonly int hubFaceID;

		private byte stepDir;

		public EdgeLoopTracker(EdMesh inEdMesh, int inEdgeID)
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
