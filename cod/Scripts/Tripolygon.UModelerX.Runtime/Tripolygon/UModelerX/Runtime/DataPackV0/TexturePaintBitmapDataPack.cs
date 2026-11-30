using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct TexturePaintBitmapDataPack
	{
		[Key(0)]
		public string channel;

		[Key(1)]
		public byte[] bitmapImage;

		internal void Serialize(TexturePaintBitmap texturePaintBitmapData)
		{
		}

		internal void Deserialize(TexturePaintBitmap textureBakeData)
		{
		}
	}
}
