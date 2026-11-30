using System;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.FFT
{
	[Serializable]
	public struct WaterFFTSpectrumParams
	{
		public enum EnergySpectrumModel
		{
			Pm = 0,
			Jonswap = 1,
			Tma = 2
		}

		public const int Size = 32;

		public EnergySpectrumModel EnergySpectrum;

		[Range(0.1f, 30f)]
		public float WindSpeed;

		[Range(0f, 1f)]
		public float Scale;

		public float CutoffWavelength;

		[Range(0f, 1f)]
		public float Alignment;

		[Range(0f, 1f)]
		public float ExtraAlignment;

		[Header("Not for PM")]
		public float Fetch;

		[Range(1f, 10f)]
		public float Peaking;

		public static WaterFFTSpectrumParams Lerp(WaterFFTSpectrumParams lhs, WaterFFTSpectrumParams rhs, float t)
		{
			return default(WaterFFTSpectrumParams);
		}

		public static WaterFFTSpectrumParams GetDefaultLocal()
		{
			return default(WaterFFTSpectrumParams);
		}

		public static WaterFFTSpectrumParams GetDefaultSwell()
		{
			return default(WaterFFTSpectrumParams);
		}
	}
}
