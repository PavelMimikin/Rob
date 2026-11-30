using System;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Codex;
using Game.Global.Inventory;
using Game.Global.Models.Screens;
using Game.Global.UI;
using Game.Realm;
using Game.Realm.Sectors;
using Game.Shared;
using GameStates;
using Inputs;
using Network.Config;
using Network.Connections;
using UnityEngine;

namespace Game.Global
{
	public class RealmScreenFactory : ScreenFactory
	{
		private readonly RealmModel _realmModel;

		private readonly GlobalModel _globalModel;

		private readonly InputActions _inputActions;

		private readonly InputHandlersManager _inputHandlersManager;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BuiltInScreenContent _builtInScreenContent;

		private readonly RealmScreenContent _realmScreenContent;

		private readonly Transform _serverNotificationsContainer;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly IRoomConnections _roomConnections;

		private readonly RoomConnectionInfo _regionUserConnectionInfo;

		private readonly UiContainersView _uiContainersView;

		private readonly GameConfig _gameConfig;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions;

		private readonly RealmGridView _realmGridView;

		private readonly BuffAdapter _buffAdapter;

		private readonly UpdaterPool _updaterPool;

		public RealmScreenFactory(RealmModel realmModel, GlobalModel globalModel, InputActions inputActions, InputHandlersManager inputHandlersManager, GlobalScreenContent globalScreenContent, RealmScreenContent realmScreenContent, BuiltInScreenContent builtInScreenContent, NetworkStatusModel networkStatusModel, IRoomConnections roomConnections, RoomConnectionInfo regionUserConnectionInfo, UiContainersView uiContainersView, GameConfig gameConfig, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, RealmGridView realmGridView, UpdaterPool updaterPool)
		{
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateModalDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateSettingDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateSideMenuDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupNotificationDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePartyManagerDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupClanDialogModel()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanSettingsDialogModel()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateCodexDialogModel()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateMailDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanDialogModel()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanSearchDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanRankDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanInvitePopupView()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateClanBattleEnterDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateInfoPanelDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateBuySettlementDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateConquestSectorDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateSkinCenterDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateBattlePassPremiumDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateReputationDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateLandOwnershipDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupRealmLifeDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateChatDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateBlackListDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateTutorialFinishDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}
	}
}
