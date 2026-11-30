using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandDraw2Texture : HistoryCommand
	{
		public byte[] bitmap_image;

		public CommandDraw2Texture()
		{
		}

		public CommandDraw2Texture(int layerid, string channel, byte[] bitmap_image)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
