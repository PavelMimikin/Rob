using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct TexturePaintPropertyDataPack
	{
		[Key(0)]
		public string channel;

		[Key(1)]
		public bool active;

		[Key(2)]
		public Color32 color;

		[Key(3)]
		public float value;

		[Key(4)]
		public UnityTextureObjectLink fillTexture;

		internal void Serialize(TexturePaintProperty texturePaintPorperty)
		{
		}

		internal void Deserialize(TexturePaintProperty texturePaintPorperty)
		{
		}
	}
}
