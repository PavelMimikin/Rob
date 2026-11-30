using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SetSmoothingGroupCommand : SmoothingGroupCommand
	{
		protected override void SetSmoothingMask()
		{
		}

		public SetSmoothingGroupCommand()
		{
		}

		public SetSmoothingGroupCommand(RenderableElemIDs inSelectedElems, int mask)
		{
		}
	}
}
