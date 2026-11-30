using Content;
using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.Clan.Model;
using Game.Global.Mail.Models;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using Game.Global.Ui;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.Ui.HUD
{
	public class BattleMoneyUpdater : IUpdater
	{
		private readonly ScreenOpenChecker _screensForCopSalaryCloseChecker;

		private readonly ScreenOpenChecker _screensToHideChecker;

		private readonly ScreenOpenChecker _screensForClanCashChecker;

		private readonly ScreenOpenChecker _screensForCleanMoneyChecker;

		private readonly MapDialogModel _mapDialogModel;

		private readonly RectTransform _notificationHudContainer;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MoneyView _cleanMoneyView;

		private readonly MoneyView _copSalaryView;

		private readonly MoneyView _clanCashView;

		private readonly MoneyViewUpdater _cleanMoneyUpdater;

		private readonly ClanModel _clanModel;

		private readonly RectTransform _cleanMoneyRect;

		private readonly Transform _cleanMoneyParentContainer;

		private readonly Transform _clanCashParentContainer;

		private readonly bool _checkActiveOnMapInfo;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly MailDialogModel _mailDialogModel;

		private readonly bool _hasBribes;

		private bool _showCopSalary;

		private bool _clanCashOnTop;

		private bool _cleanMoneyShown;

		private bool? _cleanMoneyOnTop;

		private bool IsActiveBySkinCenterDialog
		{
			get
			{
				return false;
			}
		}

		public BattleMoneyUpdater(MapDialogModel mapDialogModel, GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, MoneyView cleanMoneyView, MoneyView copSalaryView, MoneyView clanCashView, IComponentInstantiateContent<ResourcePopupView> popupContent, UiContainersView uiContainersView, bool checkActiveOnMapInfo, IRegisterDisposable registerDisposable)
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

		private bool NeedShowCleanMoney()
		{
			return false;
		}

		private bool IsOfferingBribe(BattleCharacterModel model)
		{
			return false;
		}

		private void UpdateClanCash()
		{
		}

		private bool IsActive(BattleCharacterState state)
		{
			return false;
		}

		private bool NeedHide()
		{
			return false;
		}
	}
}
