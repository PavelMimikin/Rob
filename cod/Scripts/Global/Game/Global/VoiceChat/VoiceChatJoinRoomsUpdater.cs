using Core.Updater;
using Epic.OnlineServices.RTC;
using Game.Global.EpicOnlineServices;

namespace Game.Global.VoiceChat
{
	public class VoiceChatJoinRoomsUpdater : IUpdater
	{
		private const float _requestCooldown = 5f;

		private const float _requestCooldownWhenNoConnection = 15f;

		private const float _requestCooldownWhenManyParticipants = 30f;

		private static readonly OnJoinRoomCallback _onJoinRoom;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		private readonly RTCInterface _rtcInterface;

		public VoiceChatJoinRoomsUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel)
		{
		}

		public void Update()
		{
		}

		private void JoinVoiceRoom(VoiceChatRoomModel roomModel)
		{
		}

		private static void OnJoinRoom(ref JoinRoomCallbackInfo data)
		{
		}
	}
}
