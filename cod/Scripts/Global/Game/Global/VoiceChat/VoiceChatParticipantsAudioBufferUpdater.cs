using Core.Updater;
using Epic.OnlineServices.RTCAudio;
using Game.Global.EpicOnlineServices;

namespace Game.Global.VoiceChat
{
	public class VoiceChatParticipantsAudioBufferUpdater : IUpdater
	{
		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RTCAudioInterface _audioInterface;

		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		private readonly OnAudioBeforeRenderCallback _onAudioBeforeRender;

		public VoiceChatParticipantsAudioBufferUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel)
		{
		}

		public void Update()
		{
		}

		private void AddNotifyAudioBeforeRender(VoiceChatRoomModel roomModel)
		{
		}

		private void OnAudioBeforeRender(ref AudioBeforeRenderCallbackInfo data)
		{
		}

		private void RemoveNotifyAudioBeforeRender(VoiceChatRoomModel roomModel)
		{
		}
	}
}
