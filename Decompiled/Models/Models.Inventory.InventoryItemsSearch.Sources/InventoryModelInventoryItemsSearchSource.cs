using Models.Models.InventoryModel;

namespace Models.Inventory.InventoryItemsSearch.Sources;

public readonly struct InventoryModelInventoryItemsSearchSource(IInventoryModel inventory, int inventoryEntityId)
{
	public readonly IInventoryModel Inventory = null;

	public readonly int InventoryEntityId = 0;
}
