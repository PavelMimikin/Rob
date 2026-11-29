using Core.Updater;
using Game.Shared.Models;
using Inputs;

namespace Game.Global.PopupNotificationDialog;

public class PopupNotificationDialogInputHandler : IInputHandler
{
	private readonly PopupNotificationDialogModel _popupNotificationDialogModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public PopupNotificationDialogInputHandler(PopupNotificationDialogModel popupNotificationDialogModel, PopupNotificationDialogView view, InputActions inputActions, GlobalUISoundModel uiSoundModel)
	{
	}

	private void Accept()
	{
	}

	private void Decline()
	{
	}
}
