using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandChangeResolution : HistoryCommand
	{
		public int resolution;

		public int width;

		public int height;

		public CommandChangeResolution()
		{
		}

		public CommandChangeResolution(int newResolution)
		{
		}

		public CommandChangeResolution(int width, int height)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
