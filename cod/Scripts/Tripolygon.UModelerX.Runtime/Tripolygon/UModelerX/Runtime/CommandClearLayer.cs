using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandClearLayer : HistoryCommand
	{
		public Color color;

		public CommandClearLayer()
		{
		}

		public CommandClearLayer(int layerid, string channel, Color color)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
