using Models.Models.ContextMenuUseItem;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.References.Inventory;

namespace Models.Models.QuickSlots
{
	public class QuickSlotsModel
	{
		private readonly IEquipSlotsModel _equipSlots;

		private readonly IPocketsModel _pockets;

		private readonly ContextMenuUseItemModel _contextMenuUseItemModel;

		private readonly IInventoryModel _inventoryModel;

		public QuickSlotsModel(IEquipSlotsModel equipSlots, IPocketsModel pockets, ContextMenuUseItemModel contextMenuUseItemModel, IInventoryModel inventoryModel)
		{
		}

		public bool TryGetItemModel(QuickSlotDescription slot, out IInventoryItemModel itemModel)
		{
			itemModel = null;
			return false;
		}
	}
}
