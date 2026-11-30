using Content;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using Game.Global.Ui;
using Models.Models.RegionUserRealm;
using Models.Models.UserRegion;

namespace Game.MainMenu
{
	public class MainMenuCleanMoneyViewUpdater : IUpdater
	{
		private readonly MoneyView _moneyView;

		private readonly RegionUserRealmModel _realmModel;

		private readonly MoneyViewUpdater _moneyUpdater;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly UserRegionModel _userRegionModel;

		private readonly ScreenOpenChecker _checker;

		private bool _wasActive;

		private bool IsActiveBySkinCenterDialog
		{
			get
			{
				return false;
			}
		}

		public MainMenuCleanMoneyViewUpdater(GlobalModel globalModel, MainMenuModel mainMenuModel, MoneyView moneyView, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsActive()
		{
			return false;
		}
	}
}
