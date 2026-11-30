using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Models.ClanBattle;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleFlagHudViewUpdater : IUpdater
	{
		private readonly ClanBattleTeamsCacheModel _teamsCacheModel;

		private readonly ClanBattleFlagHudView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ClanBattleModel _clanBattleModel;

		private float _progressValue;

		private bool _isCaptureTextActive;

		private bool _isVisible;

		public ClanBattleFlagHudViewUpdater(ClanBattleTeamsCacheModel teamsCacheModel, ClanBattleFlagHudView view, IBattleEntitiesModel battleEntitiesModel, ClanBattleModel clanBattleModel)
		{
		}

		public void Update()
		{
		}

		private bool IsVisible(PlayerEntityModel player)
		{
			return false;
		}
	}
}
