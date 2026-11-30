using Epic.OnlineServices;

namespace Game.Global.VoiceChat
{
	public static class VoiceChatRules
	{
		public static bool CanUseVoiceRoom(GlobalModel globalModel, VoiceChatRoomModel voiceChatRoomModel, ProductUserId roomCachedProductUserId, string serverProductUserId)
		{
			return false;
		}
	}
}
