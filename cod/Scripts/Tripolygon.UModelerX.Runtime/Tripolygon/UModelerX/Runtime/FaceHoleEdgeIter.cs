namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleEdgeIter : FaceHoleElemIter
	{
		public FaceHoleEdgeIter(EdMesh inEdMesh, int inFaceHoleID)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
