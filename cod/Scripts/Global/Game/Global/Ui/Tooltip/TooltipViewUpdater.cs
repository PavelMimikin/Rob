using Game.Common;
using Game.Global.Inventory;
using UnityEngine.InputSystem;

namespace Game.Global.UI.Tooltip
{
	public class TooltipViewUpdater : BaseTooltipViewUpdater
	{
		private ITooltipContextAdapter _adapter;

		private SimpleInventoryTooltipContextAdapter _simpleInventoryContextAdapter;

		private SimpleTooltipContextAdapter _simpleContextAdapter;

		public TooltipViewUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, InputAction splitInputAction, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}
	}
}
