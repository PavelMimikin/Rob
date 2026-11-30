using Content;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.UI;
using Game.Global.Ui;

namespace Game.Battle.Ui.HUD
{
	public class BattleCryptoUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MoneyView _view;

		private readonly MoneyViewUpdater _moneyUpdater;

		private readonly ScreenOpenChecker _screensToShowChecker;

		private bool _wasActive;

		public BattleCryptoUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, MoneyView view, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void StopMoneyUpdater()
		{
		}

		private bool NeedShow()
		{
			return false;
		}
	}
}
