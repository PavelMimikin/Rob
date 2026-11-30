using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class ChangeSceneStartPerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("label_1")]
		public string From { get; set; }

		[JsonPropertyName("label_2")]
		public string To { get; set; }

		public ChangeSceneStartPerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
