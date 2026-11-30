using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.FFT
{
	public class WaterFFTRuntimeData
	{
		public float Chop;

		public WaterFFTSpectrumParams Local;

		public WaterFFTSpectrumParams Swell;

		public Texture2D EqualizerRamp0;

		public Texture2D EqualizerRamp1;

		public float EqualizerLerpValue;

		public float ReferenceWaveHeight;
	}
}
