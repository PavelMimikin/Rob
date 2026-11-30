using Models.Models.InventorySlotsModel;
using Models.References.Inventory;

namespace Models.Inventory.InventoryMask
{
	public static class InventoryMaskModel
	{
		public static bool[] Build()
		{
			return null;
		}

		public static void Clear(bool[] mask)
		{
		}

		public static void UpdateMaskByInventory(bool[] mask, IInventorySlotsModel inventorySlotsModel, int slotsCount, InventoryCellsSizeDescription inventoryCellsSizeDescription)
		{
		}

		private static void SetItemInMask(bool[] mask, int itemIndex, InventoryItemCellsSize itemCellsSize, InventoryCellsSizeDescription inventoryCellsSizeDescription)
		{
		}
	}
}
