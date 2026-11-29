using UnityEngine;
using Utils.Builder.Content.Water.Scripts.FFT;

[CreateAssetMenu(fileName = "WaterFFTSwellPreset", menuName = "ScriptableObjects/Water/FFT/SwellPreset", order = 0)]
public class WaterFFTSwellPreset : ScriptableObject
{
	[field: SerializeField]
	public WaterFFTSpectrumParams Spectrum { get; private set; }

	[field: SerializeField]
	public float ReferenceWaveHeight { get; private set; }
}
