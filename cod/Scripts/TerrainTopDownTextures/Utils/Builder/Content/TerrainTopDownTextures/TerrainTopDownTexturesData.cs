using UnityEngine;

namespace Utils.Builder.Content.TerrainTopDownTextures
{
	public class TerrainTopDownTexturesData : ScriptableObject
	{
		public Texture2D TerrainHeightTexture;

		public Vector4 TerrainCameraPositionAndAreaExtents;

		public Vector2 TerrainHeightMinMax;
	}
}
