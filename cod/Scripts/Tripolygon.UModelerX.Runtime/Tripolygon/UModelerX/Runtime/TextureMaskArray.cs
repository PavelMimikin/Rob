using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class TextureMaskArray
	{
		private GPUMemoryMananger.Texture2DContainer textureContainer;

		public Texture Texture
		{
			get
			{
				return null;
			}
		}

		public void Dispose()
		{
		}

		public void BakeTexture(byte[] polygonList)
		{
		}

		private int CalculateTextureSize(int polygonListLength)
		{
			return 0;
		}

		private Color32[] CreateColorArray(byte[] polygonList, int textureSize)
		{
			return null;
		}

		private void ReleaseTextureIfSizeChanged(int newTextureSize)
		{
		}

		private void CreateOrUpdateTexture(int textureSize, Color32[] colorArray)
		{
		}
	}
}
