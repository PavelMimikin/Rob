namespace DevToDev.Analytics.ABTest
{
	internal interface IDTDRemoteConfig
	{
		double GroupDefinitionWaiting { get; set; }

		void ApplyConfig();

		void ResetConfig();

		void CacheTestExperiment();

		void InvalidateActiveConfig();
	}
}
