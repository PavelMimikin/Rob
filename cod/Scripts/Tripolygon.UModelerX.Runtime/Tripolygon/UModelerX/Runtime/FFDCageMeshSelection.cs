using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class FFDCageMeshSelection : EdElemSelection
	{
		private FFDCageMesh cageMesh;

		public FFDCageMeshSelection(FFDCageMesh inCageMesh)
		{
		}

		public override EdMesh GetEdMesh()
		{
			return null;
		}
	}
}
