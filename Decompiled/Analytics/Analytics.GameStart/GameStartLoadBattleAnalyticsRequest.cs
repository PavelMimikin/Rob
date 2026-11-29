using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.GameStart;

public class GameStartLoadBattleAnalyticsRequest : AnalyticsRequest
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

	[JsonPropertyName("battle_name")]
	public string BattleName { get; }

	public GameStartLoadBattleAnalyticsRequest(string sessionId, GameStartStep step, string battleName)
		: base(null)
	{
	}

	public override JsonTypeInfo GetJsonTypeInfo()
	{
		return null;
	}
}
