using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct TexturePaintOutputDataPack : UMXDataPackSerializer<TexturePaintOutput>
	{
		[Key(0)]
		public string shaderval;

		[Key(1)]
		public UnityTextureObjectLink outputTexture;

		void UMXDataPackSerializer<TexturePaintOutput>.Serialize(TexturePaintOutput texturePaintOutputData)
		{
		}

		void UMXDataPackSerializer<TexturePaintOutput>.Deserialize(out TexturePaintOutput texturePaintOutputData)
		{
			texturePaintOutputData = null;
		}
	}
}
