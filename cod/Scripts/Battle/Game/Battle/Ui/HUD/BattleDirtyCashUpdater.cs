using Core.Updater;
using Game.Battle.DirtyCash;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.Ui;

namespace Game.Battle.Ui.HUD
{
	public class BattleDirtyCashUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly DirtyCashModel _dirtyCashModel;

		private readonly MoneyView _view;

		private readonly ScreenOpenChecker _screensToShowChecker;

		public BattleDirtyCashUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, DirtyCashModel dirtyCashModel, MoneyView view)
		{
		}

		public void Update()
		{
		}

		private void Refresh()
		{
		}

		private bool NeedShow()
		{
			return false;
		}
	}
}
