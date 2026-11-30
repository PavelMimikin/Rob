using Core.Updater;
using Game.Common;
using Game.Global.Chat.BlackList;
using Game.Global.VoiceChat;
using Models.Models.BattleCharacterSlots;
using Models.References;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleParticipantsMuteUpdater : IUpdater
	{
		private readonly BlackListModel _blackListModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel;

		private readonly VoiceChatViewDescription _voiceChatViewDescription;

		private readonly BattleModeDescription _battleMode;

		public VoiceChatBattleParticipantsMuteUpdater(BlackListModel blackListModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}

		private bool IsMuted(BattleCharacterSlotModel slotModel)
		{
			return false;
		}
	}
}
