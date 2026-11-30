using Core.Pool;
using Core.Updater;
using Game.Global.UI;
using Game.Global.UI.Tooltip;

namespace Game.Battle.Inventory.Tooltip
{
	public class TooltipBuyButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipModel _tooltipModel;

		private CurrentInventoryModel _currentInventoryModel;

		private InventoryIntention _inventoryIntention;

		private ItemTooltipView _itemTooltipView;

		private BlockedSlotsModel _lockedTraderItemByVendorTree;

		private ITooltipContext _tooltipContext;

		public TooltipBuyButtonUpdater Init(TooltipModel tooltipModel, CurrentInventoryModel currentInventoryModel, InventoryIntention inventoryIntention, ItemTooltipView itemTooltipView, BlockedSlotsModel lockedTraderItemByVendorTree)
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
