using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.GameStart;

public class GameStartAnalyticsRequest : AnalyticsRequest
{
	[JsonPropertyName("session_id")]
	public string SessionId { get; }

	[JsonPropertyName("step")]
	[JsonConverter(typeof(JsonStringEnumConverter<GameStartStep>))]
	public GameStartStep Step { get; }

	[JsonPropertyName("device_id")]
	public string UserDeviceId => null;

	[JsonPropertyName("is_error")]
	public bool IsError => false;

	public GameStartAnalyticsRequest(string sessionId, GameStartStep step)
		: base(null)
	{
	}

	public override JsonTypeInfo GetJsonTypeInfo()
	{
		return null;
	}
}
