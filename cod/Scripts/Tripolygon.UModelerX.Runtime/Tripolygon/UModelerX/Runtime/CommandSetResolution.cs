using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandSetResolution : HistoryCommand
	{
		public int size;

		public CommandSetResolution()
		{
		}

		public CommandSetResolution(int resolution)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
