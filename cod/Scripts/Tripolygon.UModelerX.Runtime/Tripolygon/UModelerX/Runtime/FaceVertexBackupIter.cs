namespace Tripolygon.UModelerX.Runtime
{
	public class FaceVertexBackupIter : FaceElemBackupIter
	{
		public FaceVertexBackupIter(EdMeshPartialBackup inEdMesh, int inFaceID, bool inReverseBackupIter = false)
			: base(null, 0)
		{
		}

		protected override int GetCurrentElem()
		{
			return 0;
		}
	}
}
