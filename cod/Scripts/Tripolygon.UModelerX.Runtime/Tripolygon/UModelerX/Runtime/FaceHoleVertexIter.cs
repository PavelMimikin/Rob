namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleVertexIter : FaceHoleElemIter
	{
		public FaceHoleVertexIter(EdMesh inEdMesh, int inFaceHoleID)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
