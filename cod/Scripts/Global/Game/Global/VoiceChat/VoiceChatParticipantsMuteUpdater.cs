using System.Collections.Generic;
using Core.Updater;
using Epic.OnlineServices;
using Epic.OnlineServices.RTCAudio;
using Game.Global.EpicOnlineServices;

namespace Game.Global.VoiceChat
{
	public class VoiceChatParticipantsMuteUpdater : IUpdater
	{
		private const float _updateReceivingCooldown = 2.5f;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RTCAudioInterface _audioInterface;

		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		private readonly Dictionary<VoiceChatRoomModel, HashSet<ProductUserId>> _receivingMuted;

		private readonly Dictionary<VoiceChatRoomModel, HashSet<ProductUserId>> _receivingProcessing;

		private readonly List<ProductUserId> _leftParticipantIds;

		private readonly OnUpdateReceivingCallback _onUpdateReceiving;

		private float _nextReceivingDisableTime;

		public VoiceChatParticipantsMuteUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel)
		{
		}

		public void Update()
		{
		}

		private void RemoveLeftParticipants(VoiceChatRoomModel roomModel, HashSet<ProductUserId> receivingMuted)
		{
		}

		private void UpdateReceiving(VoiceChatRoomModel roomModel, HashSet<ProductUserId> receivingMuted, HashSet<ProductUserId> receivingProcessing)
		{
		}

		private void OnUpdateReceiving(ref UpdateReceivingCallbackInfo data)
		{
		}
	}
}
