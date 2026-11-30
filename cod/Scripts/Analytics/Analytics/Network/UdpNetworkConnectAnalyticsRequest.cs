using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Network
{
	public class UdpNetworkConnectAnalyticsRequest : AnalyticsRequest
	{
		[CompilerGenerated]
		private readonly string _003CSessionId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CAddress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsProxy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CConnectionId_003Ek__BackingField;

		[JsonPropertyName("session_id")]
		public string SessionId
		{
			[CompilerGenerated]
			get
			{
				return _003CSessionId_003Ek__BackingField;
			}
		}

		[JsonPropertyName("device_id")]
		public string UserDeviceId
		{
			get
			{
				return null;
			}
		}

		[JsonPropertyName("address")]
		public string Address
		{
			[CompilerGenerated]
			get
			{
				return _003CAddress_003Ek__BackingField;
			}
		}

		[JsonPropertyName("is_proxy")]
		public bool IsProxy
		{
			[CompilerGenerated]
			get
			{
				return _003CIsProxy_003Ek__BackingField;
			}
		}

		[JsonPropertyName("connection_id")]
		public string ConnectionId
		{
			[CompilerGenerated]
			get
			{
				return _003CConnectionId_003Ek__BackingField;
			}
		}

		public UdpNetworkConnectAnalyticsRequest(string sessionId, string address, bool isProxy, string connectionId)
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
