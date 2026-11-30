namespace Tripolygon.UModelerX.Runtime
{
	public class FaceLoopTracker : UMXTracker
	{
		private readonly int initFace1ID;

		private int currentEdgeID;

		private byte stepDir;

		private int maxStepCount;

		private int stepCounter;

		private int initFace0ID
		{
			get
			{
				return 0;
			}
		}

		public FaceLoopTracker(EdMesh inEdMesh, int inFace0ID, int inFace1ID, int inMaxStepCount = -1)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}

		private bool TurnAround()
		{
			return false;
		}

		private int GetInitSharedEdgeID()
		{
			return 0;
		}
	}
}
