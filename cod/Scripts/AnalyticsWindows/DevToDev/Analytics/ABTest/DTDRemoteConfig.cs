using System.Collections.Generic;

namespace DevToDev.Analytics.ABTest
{
	public static class DTDRemoteConfig
	{
		private static IDTDRemoteConfig platformConfig;

		private static DTDRemoteConfigCollection localConfig;

		private static double groupDefinitionWaiting;

		private const double TIME_OFFSET = 0.5;

		private const double MIN_TIME = 1.5;

		private static bool cacheTestExperimentRequested;

		internal static IDTDRemoteConfigListener UserConfigListener { get; set; }

		public static DTDRemoteConfigCollection Config
		{
			get
			{
				return null;
			}
		}

		public static Dictionary<string, object> Defaults
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal static bool IsCacheTestExperimentRequested
		{
			get
			{
				return false;
			}
		}

		public static double GroupDefinitionWaiting
		{
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		static DTDRemoteConfig()
		{
		}

		internal static void NotifyOnDeleteExperimentConfig()
		{
		}

		public static void CacheTestExperiment()
		{
		}

		public static void ApplyConfig()
		{
		}

		public static void ResetConfig()
		{
		}

		public static void InvalidateActiveConfig()
		{
		}
	}
}
