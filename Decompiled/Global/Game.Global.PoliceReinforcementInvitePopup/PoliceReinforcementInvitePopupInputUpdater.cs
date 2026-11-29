using Core.Updater;
using Game.Shared.Models;
using Inputs;

namespace Game.Global.PoliceReinforcementInvitePopup;

public class PoliceReinforcementInvitePopupInputUpdater : IInputHandler
{
	private readonly PoliceReinforcementInvitePopupModel _popupModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public PoliceReinforcementInvitePopupInputUpdater(PoliceReinforcementInvitePopupModel popupModel, PoliceReinforcementInvitePopupView popupView, InputActions inputActions, GlobalUISoundModel uiSoundModel)
	{
	}

	private void Accept()
	{
	}

	private void Decline()
	{
	}
}
