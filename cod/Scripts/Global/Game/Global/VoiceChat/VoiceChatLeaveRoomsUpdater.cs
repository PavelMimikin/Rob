using Core.Updater;
using Epic.OnlineServices.RTC;
using Game.Global.EpicOnlineServices;

namespace Game.Global.VoiceChat
{
	public class VoiceChatLeaveRoomsUpdater : IUpdater
	{
		private const float _requestCooldown = 5f;

		private static readonly OnLeaveRoomCallback _onLeaveRoom;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		private readonly RTCInterface _rtcInterface;

		public VoiceChatLeaveRoomsUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel)
		{
		}

		public void Update()
		{
		}

		private void LeaveVoiceRoom(VoiceChatRoomModel roomModel)
		{
		}

		private static void OnLeaveRoom(ref LeaveRoomCallbackInfo data)
		{
		}
	}
}
