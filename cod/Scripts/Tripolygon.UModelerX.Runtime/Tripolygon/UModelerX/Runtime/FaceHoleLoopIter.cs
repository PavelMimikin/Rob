namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleLoopIter : FaceHoleElemIter
	{
		public FaceHoleLoopIter(EdMesh inEdMesh, int inFaceHoleID)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
