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

namespace Game.Global;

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

	private (IUpdater, IRegisterDisposable) CreateModalDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateSettingDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateSideMenuDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreatePopupNotificationDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreatePartyManagerDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreatePopupClanDialogModel()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateClanSettingsDialogModel()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateCodexDialogModel()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateMailDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateClanDialogModel()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateClanSearchDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateClanRankDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateClanInvitePopupView()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateClanBattleEnterDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateInfoPanelDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateBuySettlementDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateConquestSectorDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateSkinCenterDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateBattlePassPremiumDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateReputationDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateLandOwnershipDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreatePopupRealmLifeDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateChatDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateBlackListDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateTutorialFinishDialog()
	{
		return default;
	}
}
