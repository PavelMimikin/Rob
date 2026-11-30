using Core.Updater;
using Epic.OnlineServices;
using Epic.OnlineServices.RTCAudio;
using Game.Global.EpicOnlineServices;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleDebugSpamRequestsUpdater : IUpdater
	{
		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RTCAudioInterface _audioInterface;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly OnUpdateReceivingCallback _onUpdateReceiving;

		private readonly OnUpdateSendingCallback _onUpdateSending;

		private float _nextSpamTime;

		private bool _isSpamming;

		private bool _isReceivingAudioEnabled;

		private bool _isSendingAudioEnabled;

		public VoiceChatBattleDebugSpamRequestsUpdater(EosGlobalModel eosGlobalModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private void RestoreState()
		{
		}

		private void SpamUpdateReceiving()
		{
		}

		private void UpdateReceiving(ProductUserId participantId, bool isAudioEnabled)
		{
		}

		private void OnUpdateReceiving(ref UpdateReceivingCallbackInfo data)
		{
		}

		private void SpamUpdateSending()
		{
		}

		private void UpdateSending(RTCAudioStatus audioStatus)
		{
		}

		private void OnUpdateSending(ref UpdateSendingCallbackInfo data)
		{
		}
	}
}
