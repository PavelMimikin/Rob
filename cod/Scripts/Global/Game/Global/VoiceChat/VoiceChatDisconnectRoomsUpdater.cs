using Core.Updater;
using Epic.OnlineServices.RTC;
using Game.Global.EpicOnlineServices;

namespace Game.Global.VoiceChat
{
	public class VoiceChatDisconnectRoomsUpdater : IUpdater
	{
		private static readonly OnDisconnectedCallback _onNotifyDisconnected;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		private readonly RTCInterface _rtcInterface;

		public VoiceChatDisconnectRoomsUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel)
		{
		}

		public void Update()
		{
		}

		private void AddNotifyDisconnected(VoiceChatRoomModel roomModel)
		{
		}

		private static void OnNotifyDisconnected(ref DisconnectedCallbackInfo data)
		{
		}

		private void RemoveNotifyDisconnected(VoiceChatRoomModel roomModel)
		{
		}
	}
}
