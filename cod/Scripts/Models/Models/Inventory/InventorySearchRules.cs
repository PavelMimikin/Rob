using System;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Models.Inventory
{
	public static class InventorySearchRules
	{
		public static bool FindItem(IInventoryModel inventoryModel, InventoryItemDescription itemDescription, out IInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public static bool FindItemByType(IInventoryModel inventoryModel, InventoryItemType type, out IInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public static bool FindItemByCondition(IInventoryModel inventoryModel, Func<InventoryItemDescription, bool> predicate, out IInventorySlotModel slot)
		{
			slot = null;
			return false;
		}
	}
}
