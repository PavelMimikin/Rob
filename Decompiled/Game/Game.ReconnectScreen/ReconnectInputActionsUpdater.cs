using Core.Updater;
using Game.Global.Models;
using Game.Shared.Models;
using Game.Shared.Models.Screens;
using GameStates;
using Inputs;

namespace Game.ReconnectScreen;

public class ReconnectInputActionsUpdater : IInputHandler
{
	private readonly IScreenModel _dialogModel;

	private readonly ConnectionState _connectionState;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly ConnectGameLoggerModel _connectGameLoggerModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public ReconnectInputActionsUpdater(IScreenModel dialogModel, ReconnectScreenView reconnectScreenView, ConnectionState connectionState, InputActions.UIActions actions, GlobalUISoundModel uiSoundModel, ConnectGameLoggerModel connectGameLoggerModel)
	{
	}

	private void OnReconnectButtonClicked()
	{
	}

	private void Reconnect()
	{
	}
}
