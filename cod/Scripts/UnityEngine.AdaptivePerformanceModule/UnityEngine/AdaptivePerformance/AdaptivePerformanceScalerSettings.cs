using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace UnityEngine.AdaptivePerformance
{
	[Serializable]
	public class AdaptivePerformanceScalerSettings
	{
		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer to adjust the application update rate using Application.TargetFramerate")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveFramerate;

		[Tooltip("Settings for a scaler used by the Indexer to adjust the resolution of all render targets that allow dynamic resolution.")]
		[SerializeField]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveResolution;

		[Tooltip("Settings for a scaler used by the Indexer to control if dynamic batching is enabled.")]
		[SerializeField]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveBatching;

		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer for adjusting at what distance LODs are switched.")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveLOD;

		[Tooltip("Settings for a scaler used by the Indexer to adjust the size of the palette used for color grading in URP.")]
		[SerializeField]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveLut;

		[Tooltip("Settings for a scaler used by the Indexer to adjust the level of antialiasing.")]
		[SerializeField]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveMSAA;

		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer to adjust the number of shadow cascades to be used.")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveShadowCascade;

		private const string obsoleteMsg = "AdaptiveShadowCascades has been renamed. Please use AdaptiveShadowCascade. (UnityUpgradable) -> AdaptiveShadowCascade";

		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer to change the distance at which shadows are rendered.")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveShadowDistance;

		[Tooltip("Settings for a scaler used by the Indexer to adjust the resolution of shadow maps.")]
		[SerializeField]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveShadowmapResolution;

		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer to adjust the quality of shadows.")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveShadowQuality;

		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer to change if objects in the scene are sorted by depth before rendering to reduce overdraw.")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveSorting;

		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer to disable transparent objects rendering")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveTransparency;

		[Tooltip("Settings for a scaler used by the Indexer to change the view distance")]
		[SerializeField]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveViewDistance;

		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer to change physics properties")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptivePhysics;

		[Tooltip("Settings for a scaler used by the Indexer to change decal properties")]
		[SerializeField]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveDecals;

		[SerializeField]
		[Tooltip("Settings for a scaler used by the Indexer to change the layer culling distance")]
		private AdaptivePerformanceScalerSettingsBase m_AdaptiveLayerCulling;

		private AdaptivePerformanceScalerSettingsBase[] m_DefaultScalerSettings;

		private ReadOnlyCollection<AdaptivePerformanceScalerSettingsBase> m_ReadOnlyDefaultScalerSettings;

		internal static readonly List<Type> k_DefaultScalerNames;

		public AdaptivePerformanceScalerSettingsBase AdaptiveFramerate
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveResolution
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveBatching
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveLOD
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveLut
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveMSAA
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("AdaptiveShadowCascades has been renamed. Please use AdaptiveShadowCascade. (UnityUpgradable) -> AdaptiveShadowCascade", false)]
		public AdaptivePerformanceScalerSettingsBase AdaptiveShadowCascades
		{
			get
			{
				return null;
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveShadowCascade
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveShadowDistance
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveShadowmapResolution
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveShadowQuality
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveSorting
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveTransparency
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveViewDistance
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptivePhysics
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveDecals
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AdaptivePerformanceScalerSettingsBase AdaptiveLayerCulling
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public IReadOnlyList<AdaptivePerformanceScalerSettingsBase> DefaultScalerSettings
		{
			get
			{
				return null;
			}
		}

		public void ApplySettings(AdaptivePerformanceScalerSettings settings)
		{
		}

		private void ApplySettingsBase(AdaptivePerformanceScalerSettingsBase destination, AdaptivePerformanceScalerSettingsBase sources)
		{
		}

		private void SyncDefaultScalerSettings()
		{
		}
	}
}
