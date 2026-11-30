using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class LocationFpsPerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("value_1")]
		public int Fps { get; set; }

		[JsonPropertyName("label_1")]
		public string Location { get; set; }

		[JsonPropertyName("label_2")]
		public string Point { get; set; }

		public LocationFpsPerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
