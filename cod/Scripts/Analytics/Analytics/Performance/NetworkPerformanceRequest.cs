using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class NetworkPerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("label_1")]
		public string ConnectionId { get; set; }

		[JsonPropertyName("label_2")]
		public string Location { get; set; }

		[JsonPropertyName("label_3")]
		public string Cluster { get; set; }

		[JsonPropertyName("value_1")]
		public int PingP50 { get; set; }

		[JsonPropertyName("value_2")]
		public int PingP95 { get; set; }

		[JsonPropertyName("value_3")]
		public int PingMax { get; set; }

		[JsonPropertyName("x1")]
		public float PacketLoss { get; set; }

		public NetworkPerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
