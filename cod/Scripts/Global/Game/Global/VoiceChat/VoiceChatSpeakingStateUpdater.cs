using System.Collections.Generic;
using Core.Updater;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAudio;
using Game.Global.Chat;
using Game.Global.EpicOnlineServices;
using Game.Global.Settings;

namespace Game.Global.VoiceChat
{
	public class VoiceChatSpeakingStateUpdater : IUpdater
	{
		private readonly GameSettingsModel _gameSettingsModel;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RTCInterface _rtcInterface;

		private readonly RTCAudioInterface _audioInterface;

		private readonly VoiceChatGlobalModel _voiceChatGlobalModel;

		private readonly ChatRestrictionModel _chatRestrictionModel;

		private readonly VoiceChatViewDescription _voiceChatViewDescription;

		private readonly Dictionary<VoiceChatRoomModel, RTCAudioStatus?> _roomAudioStatuses;

		private readonly HashSet<VoiceChatRoomModel> _audioStatusProcessingRooms;

		private readonly Dictionary<VoiceChatRoomModel, float> _roomVolumes;

		private readonly HashSet<VoiceChatRoomModel> _volumeProcessingRooms;

		private readonly OnRoomBeforeJoinCallback _onRoomBeforeJoin;

		private readonly OnUpdateSendingCallback _onUpdateSending;

		private readonly OnUpdateSendingVolumeCallback _onUpdateSendingVolume;

		public VoiceChatSpeakingStateUpdater(GlobalModel globalModel, VoiceChatViewDescription voiceChatViewDescription)
		{
		}

		public void Update()
		{
		}

		private void AddNotifyRoomBeforeJoin(VoiceChatRoomModel roomModel)
		{
		}

		private void OnRoomBeforeJoin(ref RoomBeforeJoinCallbackInfo data)
		{
		}

		private void RemoveNotifyRoomBeforeJoin(VoiceChatRoomModel roomModel)
		{
		}

		private void UpdateAudioStatus(VoiceChatRoomModel roomModel)
		{
		}

		private RTCAudioStatus GetAudioStatus(VoiceChatRoomModel roomModel)
		{
			return RTCAudioStatus.Unsupported;
		}

		private void SendAudioStatus(VoiceChatRoomModel roomModel, RTCAudioStatus audioStatus)
		{
		}

		private void OnUpdateSending(ref UpdateSendingCallbackInfo data)
		{
		}

		private void UpdateVolume(VoiceChatRoomModel roomModel)
		{
		}

		private float GetVolume()
		{
			return 0f;
		}

		private void SendVolume(VoiceChatRoomModel roomModel, float volume)
		{
		}

		private void OnUpdateSendingVolume(ref UpdateSendingVolumeCallbackInfo data)
		{
		}
	}
}
