using Core.Updater;
using Inputs;

namespace Game.ReloadAddressablesDialog;

public class ReloadAddressablesInputActionUpdater : IInputHandler
{
	private readonly ReloadAddressablesDialogModel _model;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public ReloadAddressablesInputActionUpdater(ReloadAddressablesDialogModel model, ReloadAddressablesDialogView view)
	{
	}

	private void OnOkButtonClicked()
	{
	}

	private void OnCancelButtonClicked()
	{
	}
}
