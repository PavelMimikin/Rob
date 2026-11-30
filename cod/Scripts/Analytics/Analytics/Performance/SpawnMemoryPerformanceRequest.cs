using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class SpawnMemoryPerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("value_1")]
		public int Memory { get; set; }

		[JsonPropertyName("label_1")]
		public string Location { get; set; }

		public SpawnMemoryPerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
