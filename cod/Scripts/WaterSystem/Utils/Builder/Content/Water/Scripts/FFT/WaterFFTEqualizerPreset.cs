using System;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.FFT
{
	[CreateAssetMenu(fileName = "WaterFFTEqualizerPreset", menuName = "ScriptableObjects/Water/FFT/EqualizerPreset", order = 0)]
	public class WaterFFTEqualizerPreset : ScriptableObject
	{
		private enum FilterType
		{
			Bell = 0,
			HighShelf = 1,
			LowShelf = 2
		}

		[Serializable]
		private struct Filter
		{
			public const float MinWidth = 0.1f;

			public FilterType Type;

			[Range(-1.5f, 3.5f)]
			public float Center;

			[Range(-1f, 2f)]
			public float Value;

			[Range(0.1f, 3f)]
			public float Width;

			public float Evaluate(float x)
			{
				return 0f;
			}
		}

		public const float XMin = -1.5f;

		public const float XMax = 3.5f;

		private const int _resolution = 128;

		private static readonly Color[] _colors;

		private static Texture2D _defaultRamp;

		[SerializeField]
		private Filter[] _scaleFilters;

		[SerializeField]
		private Filter[] _chopFilters;

		private Texture2D _cachedRamp;

		public static Texture2D GetDefaultRamp()
		{
			return null;
		}

		public Texture2D GetRamp()
		{
			return null;
		}

		public void ReleaseRamp()
		{
		}

		private void BakeRamp()
		{
		}

		private static float EvaluateFiltersArray(Filter[] filters, float x)
		{
			return 0f;
		}
	}
}
