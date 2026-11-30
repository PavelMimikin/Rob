namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleUVIter : FaceHoleElemIter
	{
		protected readonly int UVChannel;

		public FaceHoleUVIter(EdMesh inEdMesh, int inFaceHoleID, int uvChannel)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
