namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleLoopBackupIter : FaceHoleElemBackupIter
	{
		public FaceHoleLoopBackupIter(EdMeshPartialBackup inEdMesh, int inFaceHoleID)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
