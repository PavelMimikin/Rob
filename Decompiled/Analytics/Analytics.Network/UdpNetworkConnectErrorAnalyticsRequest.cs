using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Network;

public class UdpNetworkConnectErrorAnalyticsRequest : AnalyticsRequest
{
	[JsonPropertyName("session_id")]
	public string SessionId { get; }

	[JsonPropertyName("device_id")]
	public string UserDeviceId => null;

	[JsonPropertyName("address")]
	public string Address { get; }

	[JsonPropertyName("is_proxy")]
	public bool IsProxy { get; }

	[JsonPropertyName("connection_id")]
	public string ConnectionId { get; }

	[JsonPropertyName("error")]
	public string Error { get; }

	public UdpNetworkConnectErrorAnalyticsRequest(string sessionId, string address, bool isProxy, string connectionId, string error)
		: base(null)
	{
	}

	public override JsonTypeInfo GetJsonTypeInfo()
	{
		return null;
	}
}
