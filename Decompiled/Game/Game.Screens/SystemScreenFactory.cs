using Core;
using Core.Updater;
using Game.Global.Models;
using Game.Global.Models.Screens;
using Inputs;
using Start;

namespace Game.Screens;

public class SystemScreenFactory : ScreenFactory
{
	private readonly GameModel _gameModel;

	private readonly ViewContainer _viewContainer;

	private readonly InputActions _inputActions;

	private readonly InputHandlersManager _inputHandlersManager;

	private readonly ConnectGameLoggerModel _connectGameLoggerModel;

	public SystemScreenFactory(GameModel gameModel, ViewContainer viewContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, ConnectGameLoggerModel connectGameLoggerModel)
	{
	}

	private (IUpdater, IRegisterDisposable) CreateReconnectDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateMobileConnectionDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateReloadAddressablesDialog()
	{
		return default;
	}

	private (IUpdater, IRegisterDisposable) CreateHardwareWarningDialog()
	{
		return default;
	}
}
