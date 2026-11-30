using System;
using System.Collections.Generic;

namespace Network.Config
{
	public class GameConfig
	{
		public List<string> ServerUrls;

		public IReadOnlyDictionary<string, IReadOnlyList<string>> RegionUrls;

		public bool IsMaintenance;

		public int MinBuildNumber;

		public string PrivacyPolicyUrl;

		public string GameSupportUrl;

		public List<string> SteamOpsUrls;

		public List<string> ReferencesUrls;

		public string ReferencesHash;

		public bool PerformanceMonitoring;

		public TimeSpan TpmEkTimeout;

		public EosConfig EosConfig;

		public List<string> ProxyConfigUrls;

		public bool DevMode;
	}
}
