using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Game.Start
{
	public class GameConfigDto
	{
		[JsonRequired]
		[JsonPropertyName("server_urls")]
		public List<string> ServerUrls { get; set; }

		[JsonRequired]
		[JsonPropertyName("regions")]
		public Dictionary<string, List<string>> Regions { get; set; }

		[JsonRequired]
		[JsonPropertyName("maintenance_window")]
		public bool MaintenanceWindow { get; set; }

		[JsonRequired]
		[JsonPropertyName("platforms")]
		public Dictionary<string, PlatformConfigDto> Platforms { get; set; }

		[JsonRequired]
		[JsonPropertyName("authorization_privacy_policy_url")]
		public string PrivacyPolicyUrl { get; set; }

		[JsonRequired]
		[JsonPropertyName("game_support_url")]
		public string GameSupportUrl { get; set; }

		[JsonRequired]
		[JsonPropertyName("steam_ops_urls")]
		public List<string> SteamOpsUrls { get; set; }

		[JsonRequired]
		[JsonPropertyName("references")]
		public List<string> References { get; set; }

		[JsonRequired]
		[JsonPropertyName("references_hash")]
		public string ReferencesHash { get; set; }

		[JsonPropertyName("performance_monitoring")]
		public bool? PerformanceMonitoring { get; set; }

		[JsonPropertyName("tpm_ek_timeout_ms")]
		public int? TpmEkTimeoutMs { get; set; }

		[JsonRequired]
		[JsonPropertyName("client_id")]
		public string ClientId { get; set; }

		[JsonRequired]
		[JsonPropertyName("client_secret")]
		public string ClientSecret { get; set; }

		[JsonPropertyName("proxy_config_urls")]
		public List<string> ProxyConfigUrls { get; set; }

		[JsonPropertyName("dev_mode")]
		public bool? DevMode { get; set; }
	}
}
