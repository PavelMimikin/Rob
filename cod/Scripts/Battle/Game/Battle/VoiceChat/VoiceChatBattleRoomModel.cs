using Epic.OnlineServices;
using Game.Global.VoiceChat;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleRoomModel : VoiceChatRoomModel
	{
		public VoiceChatBattleRoomModel(string roomName)
			: base(null)
		{
		}

		public override VoiceChatRoomParticipantModel CreateParticipantModel(ProductUserId productUserId)
		{
			return null;
		}
	}
}
