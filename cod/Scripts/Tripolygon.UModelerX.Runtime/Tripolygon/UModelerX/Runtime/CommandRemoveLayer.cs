using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandRemoveLayer : HistoryCommand
	{
		public int current_order;

		public TexturePaintLayer.Type layertype;

		public string layername;

		public int group;

		public CommandRemoveLayer()
		{
		}

		public CommandRemoveLayer(int layerid, TexturePaintLayer.Type layertype, string layername, int group, int current_order)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
