using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.FFT
{
	[CreateAssetMenu(fileName = "WaterFFTLocalWavesPreset", menuName = "ScriptableObjects/Water/FFT/LocalWavesPreset", order = 0)]
	public class WaterFFTLocalWavesPreset : ScriptableObject
	{
		[field: SerializeField]
		public WaterFFTSpectrumParams Spectrum { get; private set; }

		[field: SerializeField]
		public float ReferenceWaveHeight { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 2f)]
		public float Chop { get; private set; }

		[field: SerializeField]
		public WaterFFTEqualizerPreset Equalizer { get; private set; }

		[field: SerializeField]
		public float WindForce { get; private set; }
	}
}
