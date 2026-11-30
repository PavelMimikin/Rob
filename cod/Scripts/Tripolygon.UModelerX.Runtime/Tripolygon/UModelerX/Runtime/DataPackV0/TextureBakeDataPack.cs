using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct TextureBakeDataPack : UMXDataPackSerializer<TextureBakeData>
	{
		[Key(0)]
		public string name;

		[Key(1)]
		public ChannelFormat channelFormat;

		[Key(2)]
		public byte[] bitmapImage;

		void UMXDataPackSerializer<TextureBakeData>.Serialize(TextureBakeData textureBakeData)
		{
		}

		void UMXDataPackSerializer<TextureBakeData>.Deserialize(out TextureBakeData textureBakeData)
		{
			textureBakeData = null;
		}
	}
}
