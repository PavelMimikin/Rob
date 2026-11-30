using System.Collections.Generic;

namespace DevToDev.Analytics.ABTest.Platform.Windows
{
	internal class PlatformRemoteConfig : IDTDRemoteConfig
	{
		public Dictionary<string, object> Defaults
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public double GroupDefinitionWaiting
		{
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		public void ApplyConfig()
		{
		}

		public void ResetConfig()
		{
		}

		public void CacheTestExperiment()
		{
		}

		public void InvalidateActiveConfig()
		{
		}
	}
}
