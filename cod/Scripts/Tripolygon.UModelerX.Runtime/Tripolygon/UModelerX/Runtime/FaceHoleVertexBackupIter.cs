namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleVertexBackupIter : FaceHoleElemBackupIter
	{
		public FaceHoleVertexBackupIter(EdMeshPartialBackup inEdMesh, int inFaceHoleID)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
