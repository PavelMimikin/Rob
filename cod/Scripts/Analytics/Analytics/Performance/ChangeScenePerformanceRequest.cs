using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class ChangeScenePerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("value_1")]
		public int Time { get; set; }

		[JsonPropertyName("label_1")]
		public string From { get; set; }

		[JsonPropertyName("label_2")]
		public string To { get; set; }

		public ChangeScenePerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
