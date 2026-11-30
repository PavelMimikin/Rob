using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct TexturePaintDataPack
	{
		[Key(0)]
		public int materialIndex;

		[Key(1)]
		public UnityMaterialObjectLink paintDataMaterial;

		[Key(2)]
		public int resolution;

		[Key(3)]
		public int selectedChannelIndex;

		[Key(4)]
		public TexturePaintChannelDataPack[] textureChannel;

		[Key(5)]
		public TextureBakeDataPack[] textureBakeData;

		[Key(6)]
		public TexturePaintOutputDataPack[] textureOutputData;

		[Key(7)]
		public TexturePaintLayerDataPack[] textureLayerData;

		[Key(8)]
		public int[] layerOrder;

		internal void Serialize(TexturePaintData texturePaintData)
		{
		}

		internal void Deserialize(out TexturePaintData texturePaintData)
		{
			texturePaintData = null;
		}
	}
}
