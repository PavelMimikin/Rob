using Core.Pool;
using Core.Updater;
using Game.Global.UI;
using Game.Global.UI.Tooltip;

namespace Game.Battle.Inventory.Tooltip
{
	public class TooltipUnequipButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipModel _tooltipModel;

		private ItemTooltipView _tooltipView;

		private InventoryIntention _inventoryIntention;

		private ITooltipContext _tooltipContext;

		public TooltipUnequipButtonUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView, InventoryIntention inventoryIntention)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsActive(ITooltipContext tooltipContext)
		{
			return false;
		}

		private bool IsInteractable(ITooltipContext tooltipContext)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
