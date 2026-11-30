using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class BattleReplicationPerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("label_1")]
		public string DisconnectReason { get; set; }

		[JsonPropertyName("label_2")]
		public string Location { get; set; }

		[JsonPropertyName("label_3")]
		public string Cluster { get; set; }

		[JsonPropertyName("value_1")]
		public int Wholes { get; set; }

		[JsonPropertyName("value_2")]
		public int DataStalls { get; set; }

		[JsonPropertyName("value_3")]
		public int DataStallsMs { get; set; }

		[JsonPropertyName("x1")]
		public float Seconds { get; set; }

		public BattleReplicationPerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
