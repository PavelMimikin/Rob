using System.Runtime.CompilerServices;
using Models.Models.InventoryModel;

namespace Models.Inventory.InventoryItemsSearch.Sources
{
	[IsReadOnly]
	public struct InventoryModelInventoryItemsSearchSource
	{
		public readonly IInventoryModel Inventory;

		public readonly int InventoryEntityId;

		public InventoryModelInventoryItemsSearchSource(IInventoryModel inventory, int inventoryEntityId)
		{
			Inventory = null;
			InventoryEntityId = 0;
		}
	}
}
