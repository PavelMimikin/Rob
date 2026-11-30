namespace Tripolygon.UModelerX.Runtime
{
	public class FaceHoleEdgeBackupIter : FaceHoleElemBackupIter
	{
		public FaceHoleEdgeBackupIter(EdMeshPartialBackup inEdMesh, int inFaceHoleID)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
