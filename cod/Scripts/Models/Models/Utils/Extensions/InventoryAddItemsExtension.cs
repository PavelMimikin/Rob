using System.Collections.Generic;
using Models.Models.InventoryModel;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class InventoryAddItemsExtension
	{
		public static bool TryAddItems(IInventoryModel inventoryModel, IReadOnlyList<InventoryItemWithAmount> items)
		{
			return false;
		}

		private static int CompareItemsSize(InventoryItemWithAmount x, InventoryItemWithAmount y)
		{
			return 0;
		}
	}
}
