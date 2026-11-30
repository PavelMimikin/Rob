using System.Collections.Generic;
using UnityEngine.Bindings;

namespace UnityEngine.AdaptivePerformance
{
	public class IAdaptivePerformanceSettings : ScriptableObject
	{
		[SerializeField]
		[Tooltip("Enable Logging in Devmode")]
		private bool m_Logging;

		[SerializeField]
		[Tooltip("Automatic Performance Mode")]
		private bool m_AutomaticPerformanceModeEnabled;

		[SerializeField]
		[Tooltip("Automatic Game Mode")]
		private bool m_AutomaticGameModeEnabled;

		[Tooltip("Enables the CPU and GPU boost mode before engine startup to decrease startup time.")]
		[SerializeField]
		private bool m_EnableBoostOnStartup;

		[Min(1f)]
		[SerializeField]
		[Tooltip("Logging Frequency (Development mode only)")]
		private int m_StatsLoggingFrequencyInFrames;

		[Tooltip("Indexer Settings")]
		[SerializeField]
		private AdaptivePerformanceIndexerSettings m_IndexerSettings;

		[Tooltip("Scaler Settings")]
		[SerializeField]
		private AdaptivePerformanceScalerSettings m_ScalerSettings;

		[SerializeField]
		private List<AdaptivePerformanceScaler> m_AddedScalerViaScan;

		[SerializeReference]
		private AdaptivePerformanceScalerProfile m_ActiveScalerProfile;

		[SerializeField]
		private AdaptivePerformanceScalerProfile[] m_scalerProfileList;

		[SerializeField]
		internal int m_DefaultScalerProfilerIndex;

		[SerializeField]
		private int k_AssetVersion;

		public bool logging
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool automaticPerformanceMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool automaticGameMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool enableBoostOnStartup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int statsLoggingFrequencyInFrames
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public AdaptivePerformanceIndexerSettings indexerSettings
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettings scalerSettings
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerProfile[] ScalerProfiles
		{
			get
			{
				return null;
			}
		}

		public AdaptivePerformanceScalerProfile ActiveScalerProfile
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[VisibleToOtherModules(new string[] { "UnityEditor.AdaptivePerformanceModule" })]
		internal List<AdaptivePerformanceScaler> AddedScalerViaScan
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int defaultScalerProfilerIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public void AddScalerProfileWithDefaultScalers(string name = "")
		{
		}

		public void DeleteScalerProfileAt(int index)
		{
		}

		public void LoadScalerProfile(string scalerProfileName)
		{
		}

		private bool ApplyScalerProfileToAllScalers()
		{
			return false;
		}

		public string[] GetAvailableScalerProfiles()
		{
			return null;
		}

		public void OnEnable()
		{
		}
	}
}
