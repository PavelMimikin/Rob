using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class InventoryWithPocketSwapMessage : InventorySwapMessage
	{
		public InventoryWithPocketSwapMessage(InventorySlotDescription inventorySource, InventorySlotDescription inventoryDestination, PocketSlotDescription pocketSlot)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
