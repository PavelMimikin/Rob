using System;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using UnityEngine.InputSystem;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardTooltipInputUpdater : IUpdater
	{
		private readonly TooltipModel _tooltipModel;

		private readonly Func<bool> _isScrolling;

		private readonly InputAction _clickAction;

		private readonly bool _isHoverMode;

		private readonly IUpdater _inputUpdater;

		public BattlePassRewardTooltipInputUpdater(PointerButtonsItemModel tooltipItems, TooltipModel tooltipModel, Func<bool> isScrolling, PointerButtonDelayInputUpdater.TriggerMode triggerMode, InputAction clickAction)
		{
		}

		public void Update()
		{
		}

		private bool IsBlocked()
		{
			return false;
		}
	}
}
