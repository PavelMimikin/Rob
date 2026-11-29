using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.ClientEvents;

public class ClientEventAnalyticsRequest : AnalyticsRequest
{
	[JsonPropertyName("location")]
	public string Location { get; }

	[JsonPropertyName("tag")]
	public ClientEventTag EventTag { get; }

	[JsonPropertyName("authority")]
	public long Authority { get; }

	[JsonPropertyName("label_1")]
	public string Label1 { get; }

	[JsonPropertyName("label_2")]
	public string Label2 { get; }

	public ClientEventAnalyticsRequest(string location, ClientEventTag eventTag, long authority, ClientEventLabel label1 = ClientEventLabel.None, string label2 = null)
		: base(null)
	{
	}

	public ClientEventAnalyticsRequest(string location, ClientEventTag eventTag, long authority, string label1, string label2)
		: base(null)
	{
	}

	public override JsonTypeInfo GetJsonTypeInfo()
	{
		return null;
	}
}
