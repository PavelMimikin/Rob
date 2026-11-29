using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Network;

public class UdpNetworkConnectAnalyticsRequest : AnalyticsRequest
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

	public UdpNetworkConnectAnalyticsRequest(string sessionId, string address, bool isProxy, string connectionId)
		: base(null)
	{
	}

	public override JsonTypeInfo GetJsonTypeInfo()
	{
		return null;
	}
}
