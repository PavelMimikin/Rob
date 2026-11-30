using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandChangeLayerGroupAndOrder : HistoryCommand
	{
		public int nextitem;

		public int current_order;

		public int oldgroup;

		public int group;

		public CommandChangeLayerGroupAndOrder()
		{
		}

		public CommandChangeLayerGroupAndOrder(int layerid, int group, int nextitem, int current_order, int oldgroup)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
