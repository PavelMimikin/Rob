using Core;
using Core.Updater;
using Inputs;

namespace Game.Battle.PopUpPresentationDialog;

public class PopUpPresentationDialogInputHandler : IInputHandler
{
	private readonly PopUpPresentationDialogModel _dialogModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public PopUpPresentationDialogInputHandler(PopUpPresentationDialogModel dialogModel, InputActions inputActions, PopUpPresentationDialogView dialogView, IRegisterDisposable registerDisposable)
	{
	}

	private void CloseDialog()
	{
	}
}
