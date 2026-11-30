using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandTextureDilation : HistoryCommand
	{
		public int dilationpixel;

		public CommandTextureDilation()
		{
		}

		public CommandTextureDilation(int layerid, string channel, int dilationPixel)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		private void TextureDilation(TexturePaintData texturePaintData, int layerid, string channel, int dilationPixelCount = 8, bool clearEdge = true)
		{
		}
	}
}
