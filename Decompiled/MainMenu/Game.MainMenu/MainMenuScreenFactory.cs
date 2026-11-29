using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Models.Screens;
using Game.Global.UI;
using Game.Global.UserInited;
using Game.Shared;
using GameStates;
using Inputs;
using Network.Config;
using Network.Connections;

namespace Game.MainMenu;

public class MainMenuScreenFactory : ScreenFactory
{
	private readonly GlobalModel _globalModel;

	private readonly BuiltInScreenContent _builtInScreenContent;

	private readonly GlobalScreenContent _globalScreenContent;

	private readonly MainMenuModel _mainMenuModel;

	private readonly MainMenuScreenContent _mainMenuScreenContent;

	private readonly NetworkStatusModel _networkStatusModel;

	private readonly ConnectionState _connectionState;

	private readonly InputHandlersManager _inputHandlersManager;

	private readonly InputActions _inputActions;

	private readonly UiContainersView _uiContainersView;

	private readonly IRoomConnections _roomConnections;

	private readonly MainMenuGlobalModel _mainMenuGlobalModel;

	private readonly IInitedModel _regionUserInitedModel;

	private readonly GameConfig _gameConfig;

	private readonly MainMenuModalDialogFactory _mainMenuModalDialogFactory;

	private readonly UpdaterPool _updaterPool;

	public MainMenuScreenFactory(GlobalModel globalModel, MainMenuModalDialogFactory mainMenuModalDialogFactory, BuiltInScreenContent builtInScreenContent, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, UiContainersView uiContainersView, MainMenuModel mainMenuModel, MainMenuScreenContent mainMenuScreenContent, NetworkStatusModel networkStatusModel, ConnectionState connectionState, IRoomConnections roomConnections, MainMenuGlobalModel mainMenuGlobalModel, IInitedModel regionUserInitedModel, GameConfig gameConfig, UpdaterPool updaterPool)
	{
	}

	private (IUpdater, IRegisterDisposable) CreateSettingDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateModalDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateMainMenuDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateReputationDialog()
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

	private (IUpdater, IRegisterDisposable) CreateBlackListDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateFutureUpdatesDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateTutorialFinishDialog()
	{
		return default;
	}
}
