using Core.Updater;
using Inputs;

namespace Game.Global.ProcessingDialog;

public class ProcessingDialogInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;
}
