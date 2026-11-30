using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.TopDownTextures
{
	public class WaterTopDownTexturesData : ScriptableObject
	{
		public Texture2D DistanceToShoreTexture;

		public Vector4 MinMaxDistance;

		public Texture2D VoronoiNoisesTexture;
	}
}
