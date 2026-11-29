using Core.Updater;
using Game.Shared.Models;
using Inputs;

namespace Game.MainMenu.FutureUpdates;

public class FutureUpdatesDialogInputHandler : IInputHandler
{
	private readonly FutureUpdatesDialogModel _dialogModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public FutureUpdatesDialogInputHandler(FutureUpdatesDialogModel dialogModel, GlobalUISoundModel uiSoundModel, FutureUpdatesDialogView view, InputActions inputActions)
	{
	}

	private void OnClose()
	{
	}
}
