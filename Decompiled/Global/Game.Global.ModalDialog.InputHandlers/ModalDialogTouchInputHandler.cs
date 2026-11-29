using System.Collections.Generic;
using Core.Updater;
using Inputs;

namespace Game.Global.ModalDialog.InputHandlers;

public class ModalDialogTouchInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public ModalDialogTouchInputHandler(ModalDialogData modalDialogModel, ModalDialogView view, List<IUpdater> inputUpdatersFromComponents)
	{
	}
}
