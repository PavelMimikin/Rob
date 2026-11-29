using Core.Updater;
using Game.Common;
using Game.Global.UI.SideMenu.Dialog.View;
using Game.Shared.Models.Screens;
using Inputs;
using UnityEngine.Localization;

namespace Game.Global.UI.SideMenu.Dialog.Input.Handlers;

public class KeyboardMouseSideMenuDialogInputHandler : IInputHandler
{
	private readonly IScreenModel _dialogModel;

	private readonly GlobalModel _globalModel;

	private readonly CommunityReferenceDescription _communityReferenceDescription;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public KeyboardMouseSideMenuDialogInputHandler(KeyboardSideMenuDialogView sideMenuDialogView, GlobalModel globalModel, InputActions inputActions, LocalizedString playerUidCopiedLocalizedString, CommunityReferenceDescription communityReferenceDescription, GlobalScreenContent globalScreenContent)
	{
	}

	private void CloseSideMenuDialog()
	{
	}

	private void JoinDiscord()
	{
	}
}
