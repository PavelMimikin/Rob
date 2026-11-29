using Core.Updater;
using Inputs;

namespace Game.Global.LandOwnership;

public class LandOwnershipInputHandler : IInputHandler
{
	private readonly LandOwnershipDialogModel _dialogModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public LandOwnershipInputHandler(GlobalModel globalModel, LandOwnershipDialogModel dialogModel, InputActions inputActions, LandOwnershipDialogView view)
	{
	}

	private void CloseDialog()
	{
	}
}
