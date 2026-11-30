using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdMeshModified : EdMeshBackup
	{
		public int VertexSize;

		public int EdgeSize;

		public int LoopSize;

		public int FaceSize;

		public int FaceHoleSize;

		public int UVSize;

		public void UpdateModified(EdMesh edMesh, EdBuildHint hint)
		{
		}

		public bool ResetCapaticy(EdMesh edMesh)
		{
			return false;
		}

		public void RecordArrayCapacity(EdMesh edMesh)
		{
		}
	}
}
