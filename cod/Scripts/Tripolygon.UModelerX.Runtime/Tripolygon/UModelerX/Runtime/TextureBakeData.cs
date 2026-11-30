using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TextureBakeData
	{
		public string name;

		public ChannelFormat channelFormat;

		public byte[] bitmap_image;
	}
}
