using Core.Updater;
using Epic.OnlineServices.RTCData;
using Game.Global;
using Game.Global.EpicOnlineServices;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattlePlayerHideObjectIdUpdater : IUpdater
	{
		private const float _sendCooldown = 1f;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RTCDataInterface _rtcDataInterface;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly byte[] _entityIdBytes;

		private bool _shouldSendHideObject;

		private float _cooldownEndTime;

		public VoiceChatBattlePlayerHideObjectIdUpdater(GlobalModel globalModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private void SendHideObjectEntityId(int entityId)
		{
		}
	}
}
