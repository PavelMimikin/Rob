using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Network
{
	public class HttpNetworkConnectErrorAnalyticsRequest : AnalyticsRequest
	{
		[CompilerGenerated]
		private readonly string _003CSessionId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CAddress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CConnectionId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CError_003Ek__BackingField;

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

		[JsonPropertyName("connection_id")]
		public string ConnectionId
		{
			[CompilerGenerated]
			get
			{
				return _003CConnectionId_003Ek__BackingField;
			}
		}

		[JsonPropertyName("error")]
		public string Error
		{
			[CompilerGenerated]
			get
			{
				return _003CError_003Ek__BackingField;
			}
		}

		public HttpNetworkConnectErrorAnalyticsRequest(string sessionId, string address, string connectionId, string error)
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
