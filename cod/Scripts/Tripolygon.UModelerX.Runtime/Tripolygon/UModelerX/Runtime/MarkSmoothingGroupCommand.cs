using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class MarkSmoothingGroupCommand : SmoothingGroupCommand
	{
		protected override void SetSmoothingMask()
		{
		}

		public MarkSmoothingGroupCommand()
		{
		}

		public MarkSmoothingGroupCommand(RenderableElemIDs inSelectedElems, int mask)
		{
		}
	}
}
