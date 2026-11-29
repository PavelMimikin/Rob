using Core.Updater;
using Inputs;

namespace Game.Global.Tutorial;

public class TutorialFinishDialogInputUpdater : IInputHandler
{
	private readonly TutorialFinishDialogModel _dialogModel;

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public (InputMask, IUpdater)[] Handlers { get; }

	public TutorialFinishDialogInputUpdater(TutorialFinishDialogView dialogView, InputActions inputActions, TutorialFinishDialogModel dialogModel)
	{
	}

	private void OnClose()
	{
	}
}
