using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class BattleFrequentDisconnectsPerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("label_1")]
		public string Reasons { get; set; }

		[JsonPropertyName("label_2")]
		public string Location { get; set; }

		[JsonPropertyName("label_3")]
		public string Cluster { get; set; }

		[JsonPropertyName("value_1")]
		public int Disconnects { get; set; }

		[JsonPropertyName("value_2")]
		public int Ping { get; set; }

		[JsonPropertyName("value_3")]
		public int InputLoss { get; set; }

		[JsonPropertyName("x1")]
		public float PacketLoss { get; set; }

		public BattleFrequentDisconnectsPerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
