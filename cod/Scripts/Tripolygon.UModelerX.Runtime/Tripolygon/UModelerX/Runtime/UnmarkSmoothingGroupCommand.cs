using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UnmarkSmoothingGroupCommand : SmoothingGroupCommand
	{
		protected override void SetSmoothingMask()
		{
		}

		public UnmarkSmoothingGroupCommand()
		{
		}

		public UnmarkSmoothingGroupCommand(RenderableElemIDs inDeselectedElems, int mask)
		{
		}
	}
}
