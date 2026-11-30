using System;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureTextureBakeData
	{
		public string name;

		public ChannelFormat channelFormat;

		public byte[] bitmap_image;

		internal void Deserialize(TextureBakeData textureBakeData)
		{
		}
	}
}
