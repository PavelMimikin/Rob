namespace Game.Global.EpicOnlineServices
{
	public class EosGlobalModel
	{
		public readonly bool HasAntiCheat;

		public readonly bool HasVoiceChat;

		public readonly EosUserToken UserToken;

		public readonly EosPlatformInterfaces PlatformInterfaces;

		public readonly EosAntiCheatModel AntiCheatModel;

		public bool HasAnyFeature
		{
			get
			{
				return false;
			}
		}

		public bool IsServicesAvailable { get; set; }

		public bool IsVoiceChatAvailable
		{
			get
			{
				return false;
			}
		}

		public EosGlobalModel(bool hasAntiCheat, bool hasVoiceChat)
		{
		}
	}
}
