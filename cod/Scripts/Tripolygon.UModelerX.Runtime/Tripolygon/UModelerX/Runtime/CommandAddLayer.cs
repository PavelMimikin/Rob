using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandAddLayer : HistoryCommand
	{
		public Color color;

		public TexturePaintLayer.Type layertype;

		public string layername;

		public int group;

		public int index;

		public override bool ResetDrawHistoryCount
		{
			get
			{
				return false;
			}
		}

		public CommandAddLayer()
		{
		}

		public CommandAddLayer(TexturePaintLayer.Type layertype, int layerid, string name, Color color, int group, int index)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
