using ClientCore.Time;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.VoiceChat;
using Game.Global;
using Game.Global.EpicOnlineServices;
using Game.Global.Settings;

namespace Game.Battle.Entities.Player.Updaters
{
	public class TouchPlayerStatsViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public TouchPlayerStatsViewUpdater(TouchMemberPanelView uiView, IBattleEntitiesModel battleEntitiesModel, TimeModel time, GameSettingsModel gameSettingsModel, EosGlobalModel eosGlobalModel, VoiceChatBattleRoomModel voiceChatBattleRoomModel, BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
