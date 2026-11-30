using Core;
using Core.Updater;
using Game.Battle.Ui;
using Game.Global;
using Game.Global.Checkers;
using Game.Shared.Models;
using Models.Models.ClanBattle;
using Models.References.ClanBattle;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleResultNotificationViewUpdater : IUpdater
	{
		private readonly ClanBattleModel _clanBattleModel;

		private readonly ClanBattleResultNotificationView _notificationView;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly ScreenOpenChecker _checker;

		private ClanBattlePhaseDescription _wasPhase;

		private bool _hasWinner;

		public ClanBattleResultNotificationViewUpdater(ClanBattleModel clanBattleModel, ITopBattleUIView topBattleUIView, GlobalModel globalModel, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
