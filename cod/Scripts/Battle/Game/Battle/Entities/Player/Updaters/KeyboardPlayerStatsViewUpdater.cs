using ClientCore.Time;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.VoiceChat;
using Game.Global;
using Game.Global.EpicOnlineServices;
using Game.Global.Party;
using Game.Global.Settings;
using Models.Models.PublicId;

namespace Game.Battle.Entities.Player.Updaters
{
	public class KeyboardPlayerStatsViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public KeyboardPlayerStatsViewUpdater(KeyboardMemberPanelView uiView, TimeModel time, IBattleEntitiesModel battleEntitiesModel, PartyModel partyModel, PublicIdModel publicIdModel, GameSettingsModel gameSettingsModel, EosGlobalModel eosGlobalModel, VoiceChatBattleRoomModel voiceChatBattleRoomModel, BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
