using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using Inputs;

namespace Game.Global.BattlePass
{
	public class BattlePassPremiumDialogInputHandler : IInputHandler
	{
		private readonly BattlePassPremiumDialogModel _dialogModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public BattlePassPremiumDialogInputHandler(BattlePassPremiumDialogModel dialogModel, PointerButtonsItemModel tooltipItems, TooltipModel tooltipModel, GlobalUISoundModel uiSoundModel, BattlePassPurchaseRules purchaseRules, PointerButtonDelayInputUpdater.TriggerMode tooltipTriggerMode, InputActions inputActions, BattlePassPremiumDialogView view)
		{
		}

		private void OnClose()
		{
		}
	}
}
