using Content;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.Clan.Model;
using Game.Global.Mail.Models;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using Game.Global.Ui;
using Models.Models.Coins;
using UnityEngine;

namespace Game.Realm.Money
{
	public class RealmMoneyViewUpdater : IUpdater
	{
		private readonly CoinsAccessModel _coinsAccessModel;

		private readonly MoneyView _view;

		private readonly MoneyViewUpdater _cleanMoneyUpdater;

		private readonly MoneyView _clanCashView;

		private readonly ClanModel _clanModel;

		private readonly RectTransform _cleanMoneyRect;

		private readonly Transform _cleanMoneyParentContainer;

		private readonly Transform _clanCashParentContainer;

		private readonly RectTransform _notificationHudContainer;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly MailDialogModel _mailDialogModel;

		private readonly ScreenOpenChecker _checkerForCleanMoney;

		private readonly ScreenOpenChecker _checkerForClanCash;

		private bool _cleanMoneyShown;

		private bool? _cleanMoneyOnTop;

		private bool _clanCashOnTop;

		private bool IsActiveBySkinCenterDialog
		{
			get
			{
				return false;
			}
		}

		public RealmMoneyViewUpdater(GlobalModel globalModel, RealmModel realmModel, MoneyView view, MoneyView clanCashView, IComponentInstantiateContent<ResourcePopupView> popupContent, UiContainersView uiContainersView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateCleanMoney()
		{
		}

		private void SetCleanMoneyOnTop(bool onTop)
		{
		}

		private void UpdateClanCash()
		{
		}
	}
}
