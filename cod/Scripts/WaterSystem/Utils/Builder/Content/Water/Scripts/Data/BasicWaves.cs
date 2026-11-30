using System;

namespace Utils.Builder.Content.Water.Scripts.Data
{
	[Serializable]
	public class BasicWaves
	{
		public int NumWaves;

		public float Steepness;

		public float Wavelength;

		public float Direction;

		public BasicWaves(float steepness, float waveLength, float direction)
		{
		}
	}
}
