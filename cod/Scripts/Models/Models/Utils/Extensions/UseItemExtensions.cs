using Models.Models.ContextMenuUseItem;
using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.Models.SelectedQuickSlot;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class UseItemExtensions
	{
		public static bool TryGetItem(ContextMenuUseItemModel contextMenuUseItemModel, SelectedQuickSlotModel selectedQuickSlotModel, IInventoryModel inventoryModel, IPocketsModel pocketsModel, out InventoryItemDescription inventoryItemDescription)
		{
			inventoryItemDescription = null;
			return false;
		}
	}
}
