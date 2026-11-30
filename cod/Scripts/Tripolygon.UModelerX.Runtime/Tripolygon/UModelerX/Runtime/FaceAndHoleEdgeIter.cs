namespace Tripolygon.UModelerX.Runtime
{
	public class FaceAndHoleEdgeIter : FaceAndHoleElemIter
	{
		public FaceAndHoleEdgeIter(EdMesh inEdMesh, int inFaceID)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
