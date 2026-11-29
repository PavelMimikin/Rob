using Core.Updater;
using Game.Global;
using Inputs;
using UI;

namespace Game.Realm;

public class ConfiscationPopupInputHandler : IInputHandler
{
	private readonly ConfiscationModel _confiscationModel;

	private readonly ConfiscationPopupModel _confiscationPopupModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public ConfiscationPopupInputHandler(ConfiscationModel confiscationModel, ConfiscationPopupModel confiscationPopupModel, InputActions inputActions, HoldPointerButtonView pointerButtonView)
	{
	}

	private void CloseDialog()
	{
	}
}
