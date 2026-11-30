using Content;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.UI;
using Game.Global.Ui;

namespace Game.MainMenu
{
	public class MainMenuCryptoMoneyViewUpdater : IUpdater
	{
		private readonly MoneyView _moneyView;

		private readonly MoneyViewUpdater _moneyUpdater;

		private readonly ScreenOpenChecker _checker;

		private bool _wasActive;

		public MainMenuCryptoMoneyViewUpdater(GlobalModel globalModel, MainMenuModel mainMenuModel, MoneyView moneyView, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
