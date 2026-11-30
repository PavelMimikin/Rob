using Core.Updater;
using Models.Models.ClanBattle;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleTeamsProgressViewUpdater : IUpdater
	{
		private readonly ClanBattleTeamsCacheModel _teamsCacheModel;

		private readonly ClanBattleTeamsProgressView _view;

		private readonly ClanBattleModel _clanBattleModel;

		public ClanBattleTeamsProgressViewUpdater(ClanBattleTeamsCacheModel teamsCacheModel, ClanBattleTeamsProgressView view, ClanBattleModel clanBattleModel)
		{
		}

		public void Update()
		{
		}
	}
}
