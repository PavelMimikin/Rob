using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class StartGamePerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("value_1")]
		public int Time { get; set; }

		[JsonPropertyName("label_1")]
		public string SceneName { get; set; }

		public StartGamePerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
