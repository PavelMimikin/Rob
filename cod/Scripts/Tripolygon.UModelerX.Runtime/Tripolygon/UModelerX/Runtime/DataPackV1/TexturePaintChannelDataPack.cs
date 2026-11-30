using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct TexturePaintChannelDataPack : UMXDataPackSerializer<TexturePaintChannel>
	{
		public enum PixelFormat
		{
			RGB24 = 0,
			RGBA32 = 1,
			R8 = 2
		}

		[Key(0)]
		public string name;

		[Key(1)]
		public ChannelFormat channelFormat;

		[Key(2)]
		public string shaderval;

		[Key(3)]
		public ChannelMask channelmask;

		[Key(4)]
		public Color32 backgroundColor;

		void UMXDataPackSerializer<TexturePaintChannel>.Serialize(TexturePaintChannel texturePaintChannel)
		{
		}

		void UMXDataPackSerializer<TexturePaintChannel>.Deserialize(out TexturePaintChannel texturePaintChannel)
		{
			texturePaintChannel = null;
		}
	}
}
