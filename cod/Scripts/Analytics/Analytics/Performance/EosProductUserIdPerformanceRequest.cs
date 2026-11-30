using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class EosProductUserIdPerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("label_1")]
		public string ProductUserId { get; set; }

		[JsonPropertyName("label_2")]
		public string Error { get; set; }

		public EosProductUserIdPerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
