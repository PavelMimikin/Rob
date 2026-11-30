using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.GameStart
{
	public class GameStartLoadBattleAnalyticsRequest : AnalyticsRequest
	{
		[CompilerGenerated]
		private readonly string _003CSessionId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GameStartStep _003CStep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CBattleName_003Ek__BackingField;

		[JsonPropertyName("session_id")]
		public string SessionId
		{
			[CompilerGenerated]
			get
			{
				return _003CSessionId_003Ek__BackingField;
			}
		}

		[JsonPropertyName("step")]
		[JsonConverter(typeof(JsonStringEnumConverter<GameStartStep>))]
		public GameStartStep Step
		{
			[CompilerGenerated]
			get
			{
				return _003CStep_003Ek__BackingField;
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

		[JsonPropertyName("is_error")]
		public bool IsError
		{
			get
			{
				return false;
			}
		}

		[JsonPropertyName("battle_name")]
		public string BattleName
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleName_003Ek__BackingField;
			}
		}

		public GameStartLoadBattleAnalyticsRequest(string sessionId, GameStartStep step, string battleName)
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
