using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class ExternalInventoryWithPocketSwapMessage : InventorySwapMessage
	{
		public ExternalInventoryWithPocketSwapMessage(int entityId, InventorySlotDescription secondSource, InventorySlotDescription firstDestination, PocketSlotDescription pocketSlot)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
