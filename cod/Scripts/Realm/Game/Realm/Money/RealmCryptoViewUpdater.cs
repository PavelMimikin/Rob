using Content;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.UI;
using Game.Global.Ui;

namespace Game.Realm.Money
{
	public class RealmCryptoViewUpdater : IUpdater
	{
		private readonly MoneyView _moneyView;

		private readonly MoneyViewUpdater _moneyUpdater;

		private readonly ScreenOpenChecker _screensToShowChecker;

		private bool _isActive;

		public RealmCryptoViewUpdater(GlobalModel globalModel, ICoinsReadonlyModel coinsModel, MoneyView moneyView, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
