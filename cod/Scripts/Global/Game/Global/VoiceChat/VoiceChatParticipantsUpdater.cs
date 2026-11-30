using Core.Updater;
using Epic.OnlineServices.RTC;
using Game.Global.EpicOnlineServices;

namespace Game.Global.VoiceChat
{
	public class VoiceChatParticipantsUpdater : IUpdater
	{
		private static readonly OnParticipantStatusChangedCallback _onParticipantStatusChanged;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RTCInterface _rtcInterface;

		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		public VoiceChatParticipantsUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel)
		{
		}

		public void Update()
		{
		}

		private void AddNotifyParticipantStatusChanged(VoiceChatRoomModel roomModel)
		{
		}

		private static void OnParticipantStatusChanged(ref ParticipantStatusChangedCallbackInfo data)
		{
		}

		private void RemoveNotifyParticipantStatusChanged(VoiceChatRoomModel roomModel)
		{
		}
	}
}
