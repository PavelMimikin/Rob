using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandSnapshot : HistoryCommand
	{
		public byte[] bitmap_image;

		public int size;

		public bool isRawFormat;

		public int width;

		public int height;

		public override bool ResetDrawHistoryCount
		{
			get
			{
				return false;
			}
		}

		public CommandSnapshot()
		{
		}

		public CommandSnapshot(int layerid, string channel, byte[] bitmap_image, int resolution, bool isRawFormat = false)
		{
		}

		public CommandSnapshot(int layerid, string channel, byte[] bitmap_image, int width, int height, bool isRawFormat = false)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
