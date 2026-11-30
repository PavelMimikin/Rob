namespace Tripolygon.UModelerX.Runtime
{
	public class FaceAndHoleVertexIter : FaceAndHoleElemIter
	{
		public FaceAndHoleVertexIter(EdMesh inEdMesh, int inFaceID)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
