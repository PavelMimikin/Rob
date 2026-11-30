using System;

namespace DevToDev.Analytics.Storages.Data
{
	[Serializable]
	internal class RemoteConfigRecord
	{
		public string RemoteConfigData { get; set; }

		public string TestExperimentData { get; set; }

		public bool IsValid()
		{
			return false;
		}
	}
}
