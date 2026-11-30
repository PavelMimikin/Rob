using System;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureTexturePaintBitmap
	{
		public string channel;

		public byte[] bitmap_image;

		internal void Deserialize(TexturePaintBitmap textureBakeData)
		{
		}
	}
}
