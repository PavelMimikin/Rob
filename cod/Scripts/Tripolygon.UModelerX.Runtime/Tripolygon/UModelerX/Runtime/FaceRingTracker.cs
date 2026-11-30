namespace Tripolygon.UModelerX.Runtime
{
	public class FaceRingTracker : UMXTracker
	{
		private readonly int initFace1ID;

		private int currentLoopID;

		private readonly int initEdgeID;

		private int currentEdgeID;

		private int lastVID;

		private byte stepDir;

		private int initFace0ID
		{
			get
			{
				return 0;
			}
		}

		public FaceRingTracker(EdMesh inEdMesh, int inFace0ID, int inFace1ID)
			: base(null, 0)
		{
		}

		protected override bool StepNext()
		{
			return false;
		}

		private int GetFirstLoopIDOfCurrentEdge()
		{
			return 0;
		}

		private int GetCurrentFace()
		{
			return 0;
		}
	}
}
