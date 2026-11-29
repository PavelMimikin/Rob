using Core.Updater;
using Game.Common;
using Game.Global.UI.SideMenu.Dialog.View;
using Inputs;

namespace Game.Global.UI.SideMenu.Dialog.Input.Handlers;

public class TouchSideMenuDialogInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public TouchSideMenuDialogInputHandler(SideMenuDialogView sideMenuDialogView, GlobalModel globalModel, GlobalScreenContent globalScreenContent)
	{
	}
}
