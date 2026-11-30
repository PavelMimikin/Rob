using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ArraySelection : EdElemSelection
	{
		private LinearArrayPickingMesh pickingMesh;

		public ArraySelection(LinearArrayPickingMesh inPickingMesh)
		{
		}

		public override EdMesh GetEdMesh()
		{
			return null;
		}
	}
}
