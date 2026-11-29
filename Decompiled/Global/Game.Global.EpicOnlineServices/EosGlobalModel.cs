namespace Game.Global.EpicOnlineServices;

public class EosGlobalModel
{
	public readonly bool HasAntiCheat;

	public readonly bool HasVoiceChat;

	public readonly EosUserToken UserToken;

	public readonly EosPlatformInterfaces PlatformInterfaces;

	public readonly EosAntiCheatModel AntiCheatModel;

	public bool HasAnyFeature => false;

	public bool IsServicesAvailable { get; set; }

	public bool IsVoiceChatAvailable => false;

	public EosGlobalModel(bool hasAntiCheat, bool hasVoiceChat)
	{
	}
}
