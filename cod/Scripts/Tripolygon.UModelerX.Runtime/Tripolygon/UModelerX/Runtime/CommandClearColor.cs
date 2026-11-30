using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandClearColor : HistoryCommand
	{
		public Color color;

		public int size;

		public CommandClearColor()
		{
		}

		public CommandClearColor(int layerid, string channel, Color color, int resolution)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
