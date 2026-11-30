using Core.Updater;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.Prison;

namespace Game.Battle.Ui.HUD
{
	public class BattleImprisonmentUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TermImprisonmentView _view;

		private readonly ScreenOpenChecker _screensToShowChecker;

		public BattleImprisonmentUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, TermImprisonmentView view)
		{
		}

		public void Update()
		{
		}

		private bool NeedShow()
		{
			return false;
		}
	}
}
