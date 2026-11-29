using Core.Updater;
using Game.Battle.Inputs;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using Inputs;

namespace Game.Global.BattlePass;

public class BattlePassPremiumDialogInputHandler : IInputHandler
{
	private readonly BattlePassPremiumDialogModel _dialogModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public BattlePassPremiumDialogInputHandler(BattlePassPremiumDialogModel dialogModel, PointerButtonsItemModel tooltipItems, TooltipModel tooltipModel, GlobalUISoundModel uiSoundModel, BattlePassPurchaseRules purchaseRules, PointerButtonDelayInputUpdater.TriggerMode tooltipTriggerMode, InputActions inputActions, BattlePassPremiumDialogView view)
	{
	}

	private void OnClose()
	{
	}
}
