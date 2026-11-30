using UnityEngine;

namespace Utils.RealtimeLights
{
	[RequireComponent(typeof(Light))]
	public class RealtimeLight : MonoBehaviour
	{
		private float _defaultIntensity;

		[SerializeField]
		private RealtimeLightsSettings _settings;

		public Light Light { get; private set; }

		[field: SerializeField]
		public bool DontDisableWhenDisabledInSettings { get; private set; }

		public float DefaultIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public RealtimeLightsSettingsData GetSettingsData(RealtimeLightsSettings defaultSettings)
		{
			return default(RealtimeLightsSettingsData);
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
