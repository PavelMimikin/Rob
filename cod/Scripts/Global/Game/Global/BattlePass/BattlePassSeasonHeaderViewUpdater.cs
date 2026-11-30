using Core.Updater;
using Framework.Core.Now;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassSeasonHeaderViewUpdater : IUpdater
	{
		private readonly INow _now;

		private readonly BattlePassViewDescriptions _viewDescriptions;

		private readonly BattlePassSeasonHeaderView _view;

		private BattlePassDescription _battlePass;

		public BattlePassSeasonHeaderViewUpdater(INow now, BattlePassViewDescriptions viewDescriptions, BattlePassSeasonHeaderView view)
		{
		}

		public void Update()
		{
		}
	}
}
