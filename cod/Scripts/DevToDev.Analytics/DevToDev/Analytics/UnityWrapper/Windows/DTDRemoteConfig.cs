using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;

namespace DevToDev.Analytics.UnityWrapper.Windows
{
	public static class DTDRemoteConfig
	{
		private static readonly object concurrentQueue;

		private static DTDRemoteConfigCollection localConfig;

		private static IDictionary<string, object> defaultFields;

		private static IDTDRemoteConfigListener remoteConfigListener;

		public static double RemoteConfigWaiting
		{
			get
			{
				return 0.0;
			}
			set
			{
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

		public static IDictionary<string, object> Defaults
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static DTDRemoteConfigCollection Config
		{
			get
			{
				return null;
			}
		}

		static DTDRemoteConfig()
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

		private static void ResetAndDeleteConfig()
		{
		}

		private static void CopyDefaults(IDictionary<string, object> data)
		{
		}

		private static void WaitReadConfig()
		{
		}

		internal static void SetRemoteConfigListener(IDTDRemoteConfigListener listener)
		{
		}

		private static void NotifyListenerOnDeleteExperiment()
		{
		}

		internal static DTDRemoteConfigCollection GetRemoteConfigInternal()
		{
			return null;
		}

		internal static string GetRemoteConfigDataInternal()
		{
			return null;
		}

		private static void NotifyListener(IDictionary<string, ERemoteConfigSource> updatedKeys)
		{
		}

		private static string SerializeTestExperimentData()
		{
			return null;
		}

		private static string SerializeConfigDict(IDictionary<string, RemoteConfigValue> config)
		{
			return null;
		}

		private static DTDRemoteConfigCollection CloneConfig(DTDRemoteConfigCollection config)
		{
			return null;
		}

		private static DTDRemoteConfigCollection BuildLiveSnapshot()
		{
			return null;
		}

		private static string SerializeRemoteConfigData(DTDRemoteConfigCollection config)
		{
			return null;
		}

		private static DTDRemoteConfigSource ConvertSource(ERemoteConfigSource source)
		{
			return DTDRemoteConfigSource.Undefined;
		}
	}
}
