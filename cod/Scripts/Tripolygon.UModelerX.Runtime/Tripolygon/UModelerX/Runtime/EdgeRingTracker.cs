namespace Tripolygon.UModelerX.Runtime
{
	public class EdgeRingTracker : UMXTracker
	{
		private readonly int initFaceID;

		private int currentFaceID;

		private int prevFaceID;

		private byte stepDir;

		public EdgeRingTracker(EdMesh inEdMesh, int inEdgeID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}
	}
}
