using Core.Updater;
using Framework.Core.Now;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public class BattlePassSeasonViewUpdater : IUpdater
	{
		private readonly INow _now;

		private readonly BattlePassContentLoadingModel _battlePassContentLoadingModel;

		private readonly BattlePassViewDescriptions _viewDescriptions;

		private readonly BattlePassBannerView _view;

		private bool _wasSet;

		private BattlePassDescription _battlePass;

		private BattlePassViewDescription _viewDescription;

		public BattlePassSeasonViewUpdater(INow now, BattlePassContentLoadingModel battlePassContentLoadingModel, BattlePassViewDescriptions viewDescriptions, BattlePassBannerView view)
		{
		}

		public void Update()
		{
		}

		private void SetSeason(long now, bool isSeasonActive)
		{
		}

		private void SetArt()
		{
		}
	}
}
