using Core.Updater;
using Framework.Core.Now;
using Game.Global.BattlePass;
using Models.Models.BattlePass;

namespace Game.MainMenu.BattlePass
{
	public class MainMenuBattlePassWidgetViewUpdater : IUpdater
	{
		private readonly BattlePassPointsModel _pointsModel;

		private readonly BattlePassContentLoadingModel _contentLoadingModel;

		private readonly INow _now;

		private readonly MainMenuBattlePassWidgetView _view;

		private readonly BattlePassSeasonHeaderViewUpdater _seasonHeaderUpdater;

		private bool? _wasActive;

		public MainMenuBattlePassWidgetViewUpdater(BattlePassPointsModel pointsModel, BattlePassContentLoadingModel contentLoadingModel, INow now, BattlePassViewDescriptions viewDescriptions, MainMenuBattlePassWidgetView view)
		{
		}

		public void Update()
		{
		}
	}
}
