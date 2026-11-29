using Core.Updater;
using Inputs;

namespace Game.HardwareWarningDialog;

public class HardwareWarningInputActionUpdater : IInputHandler
{
	private readonly HardwareWarningDialogModel _model;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public HardwareWarningInputActionUpdater(HardwareWarningDialogModel model, HardwareWarningDialogView view)
	{
	}

	private void OnQuitButtonClicked()
	{
	}

	private void OnContinueButtonClicked()
	{
	}
}
