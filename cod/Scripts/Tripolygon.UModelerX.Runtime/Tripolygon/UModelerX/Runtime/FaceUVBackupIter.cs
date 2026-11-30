namespace Tripolygon.UModelerX.Runtime
{
	public class FaceUVBackupIter : FaceElemBackupIter
	{
		public FaceUVBackupIter(EdMeshPartialBackup inEdMesh, int inFaceID, bool inReverseBackupIter = false)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
