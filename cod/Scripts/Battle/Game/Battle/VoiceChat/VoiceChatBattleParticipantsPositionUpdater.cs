using Core;
using Core.Updater;
using Epic.OnlineServices.RTCData;
using Game.Global;
using Game.Global.EpicOnlineServices;
using Models.Models.BattleCharacterSlots;
using Models.References.Location;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleParticipantsPositionUpdater : IUpdater
	{
		private const float _positionCacheLifetime = 3f;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RTCDataInterface _rtcDataInterface;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel;

		private readonly LocationDescription _locationDescription;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		public VoiceChatBattleParticipantsPositionUpdater(GlobalModel globalModel, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void AddNotifyDataReceived()
		{
		}

		private void OnHideObjectEntityIdReceived(ref DataReceivedCallbackInfo data)
		{
		}

		private void RemoveNotifyDataReceived()
		{
		}

		private void UpdateParticipantPositions()
		{
		}
	}
}
