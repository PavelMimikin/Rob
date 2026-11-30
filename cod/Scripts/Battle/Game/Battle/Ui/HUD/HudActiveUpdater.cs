using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.Clan.Model;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Global.Settings;
using Game.Global.Social;
using Game.Global.UI;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.References;
using Models.References.Battle;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.Ui.HUD
{
	public class HudActiveUpdater : IUpdater
	{
		private enum CharacterVariantState
		{
			Idle = 0,
			Dead = 1,
			InVehicleDriver = 2,
			InVehiclePassenger = 3,
			InsideHideObject = 4,
			Arrested = 5,
			ArrestedProcess = 6,
			Knockout = 7,
			Swimming = 8
		}

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly HudActiveView _view;

		private readonly TopHudActivateView _topView;

		private readonly PersonalNotificationView _personalNotificationView;

		private readonly PersonalNotificationView _personalCodexNotificationView;

		private readonly GameObject _hudContainer;

		private readonly BattleModeDescription _battleMode;

		private readonly ClanModel _clanModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly INow _now;

		private readonly ClientCodexModel _codexModel;

		private readonly SocialModel _socialModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IChangeBufferValue<bool> _streamerMode;

		private readonly ScreenOpenChecker _screensToHideNotificationChecker;

		[TupleElementNames(new string[] { "unlocked", "viewed" })]
		private ValueTuple<int, int> _hintsCount;

		private bool _wasDeadOrArrested;

		public HudActiveUpdater(IBattleEntitiesModel battleEntitiesModel, HudActiveView view, TopHudActivateView topView, GlobalModel globalModel, BattleScreenContent battleScreenContent, BattleModel battleModel, UiContainersView uiContainersView, PersonalNotificationView personalNotificationView, PersonalNotificationView personalCodexNotificationView)
		{
		}

		public void Update()
		{
		}

		private void UpdateHudView(CharacterVariantState characterState)
		{
		}

		private void UpdateTopHudView(CharacterVariantState characterState)
		{
		}

		private static bool IsQuickSlotsVisible(CharacterVariantState characterState, bool isInVehicle, PlayerRoleDescription role)
		{
			return false;
		}

		private bool UseAvailable(CharacterVariantState characterState)
		{
			return false;
		}

		private bool IsGlobalNotificationsVisible(CharacterVariantState characterState)
		{
			return false;
		}

		private void GetVehicleState(PlayerEntityModel player, out bool inVehicle, out bool inCar, out CarModel carModel, out bool inHelicopter, out bool isDriver, out bool canChangeRadio)
		{
			inVehicle = default(bool);
			inCar = default(bool);
			carModel = null;
			inHelicopter = default(bool);
			isDriver = default(bool);
			canChangeRadio = default(bool);
		}

		private ValueTuple<bool, WeaponDescription> TryGetWeapon()
		{
			return default(ValueTuple<bool, WeaponDescription>);
		}

		private CharacterVariantState GetCharacterState(BattleCharacterModel player)
		{
			return CharacterVariantState.Idle;
		}
	}
}
