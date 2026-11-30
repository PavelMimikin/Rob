using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.FFT
{
	[CreateAssetMenu(fileName = "WaterFFTModuleSettings", menuName = "ScriptableObjects/Water/FFT/Settings", order = 0)]
	public class WaterFFTModuleSettings : ScriptableObject
	{
		private struct LerpVars
		{
			public float T;

			public WaterFFTLocalWavesPreset Start;

			public WaterFFTLocalWavesPreset End;
		}

		private enum ResolutionValue
		{
			_64 = 0x40,
			_128 = 0x80,
			_256 = 0x100,
			_512 = 0x200
		}

		private enum CascadesNumberValue
		{
			_2 = 2,
			_3 = 3,
			_4 = 4
		}

		private enum InputsProviderMode
		{
			Fixed = 0,
			Scale = 1
		}

		private const int _smallestWaveMultiplierAuto = 4;

		private const int _minWavesInCascadeAuto = 6;

		public const int ThreadsCountX = 8;

		public const int ThreadsCountY = 8;

		[Header("Simulation Settings")]
		[SerializeField]
		private ResolutionValue _resolution;

		[SerializeField]
		private CascadesNumberValue _cascadesNumber;

		[SerializeField]
		private WaterFFTSwellPreset _swell;

		[SerializeField]
		private InputsProviderMode _mode;

		[Header("InputsProviderMode == Fixed")]
		[SerializeField]
		private WaterFFTLocalWavesPreset _localWaves;

		[Header("InputsProviderMode == Scale")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _displayWindForce01;

		[SerializeField]
		private WaterFFTEqualizerPreset _defaultEqualizer;

		[SerializeField]
		[HideInInspector]
		private WaterFFTLocalWavesPreset[] _localWavesArray;

		[SerializeField]
		[HideInInspector]
		private float _maxWindForce;

		[Header("Cascade Domains")]
		[SerializeField]
		private bool _autoDomainMode;

		[SerializeField]
		private float _simulationScale;

		[Header("AutoDomainMode == false")]
		[SerializeField]
		private bool _allowOverlap;

		[Range(1f, 10f)]
		[SerializeField]
		private float _minWavesInCascade;

		[SerializeField]
		private float _c0Scale;

		[SerializeField]
		private float _c1Scale;

		[SerializeField]
		private float _c2Scale;

		[SerializeField]
		private float _c3Scale;

		[field: SerializeField]
		public ComputeShader InitialSpectrumShader { get; private set; }

		[field: SerializeField]
		public ComputeShader TimeDependentSpectrumShader { get; private set; }

		[field: SerializeField]
		public ComputeShader FFTShader { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float TimeScale { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 9f)]
		public int AnisoLevel { get; private set; }

		[field: SerializeField]
		public bool UpdateInitialSpectrumEveryFrameInPlayMode { get; private set; }

		[field: SerializeField]
		public bool UpdateInitialSpectrumEveryFrameInEditMode { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 360f)]
		public float LocalWindDirection { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 360f)]
		public float SwellDirection { get; private set; }

		[field: SerializeField]
		public float Depth { get; private set; }

		public int Resolution
		{
			get
			{
				return 0;
			}
		}

		public int CascadesNumber
		{
			get
			{
				return 0;
			}
		}

		public Vector4 LengthScales()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector4);
		}

		public void CalculateCascadeDomains(out Vector4 cutoffsLow, out Vector4 cutoffsHigh)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			cutoffsLow = default(Vector4);
			cutoffsHigh = default(Vector4);
		}

		private void CalculateCascadeDomainsManual(Vector4 lengthScales, bool allowOverlap, float minWavesInCascade, out Vector4 cutoffsLow, out Vector4 cutoffsHigh)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			cutoffsLow = default(Vector4);
			cutoffsHigh = default(Vector4);
		}

		private void OnValidate()
		{
		}

		public void UpdateRuntimeData(WaterFFTRuntimeData target)
		{
		}

		public void ReleaseRamps()
		{
		}

		private void SetValues(WaterFFTRuntimeData target, WaterFFTLocalWavesPreset preset)
		{
		}

		private void SetValues(WaterFFTRuntimeData target, WaterFFTLocalWavesPreset start, WaterFFTLocalWavesPreset end, float t)
		{
		}

		private Texture2D GetSafeRamp(WaterFFTEqualizerPreset equalizerPreset)
		{
			return null;
		}

		private static LerpVars GetLerpVars(float windForce01, float maxWindForce, WaterFFTLocalWavesPreset[] presets)
		{
			return default(LerpVars);
		}
	}
}
