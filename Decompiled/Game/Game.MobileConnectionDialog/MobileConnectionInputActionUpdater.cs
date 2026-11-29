using Core.Updater;
using Inputs;

namespace Game.MobileConnectionDialog;

public class MobileConnectionInputActionUpdater : IInputHandler
{
	private readonly MobileConnectionDialogModel _model;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public MobileConnectionInputActionUpdater(MobileConnectionDialogModel model, MobileConnectionDialogView view)
	{
	}

	private void OnOkButtonClicked()
	{
	}

	private void OnCancelButtonClicked()
	{
	}
}
