namespace Tripolygon.UModelerX.Runtime
{
	public class FaceGrowTracker : UMXTracker
	{
		private FaceAndHoleToLoopWalker faceAndHoleToLoopWalker;

		private int currentLoopID;

		protected override int LoopCheckCurrent
		{
			get
			{
				return 0;
			}
		}

		public FaceGrowTracker(EdMesh inEdMesh, int inFaceID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}
	}
}
