using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class InventoryWithExternalInventorySwapMessage : InventorySwapMessage
	{
		public InventoryWithExternalInventorySwapMessage(InventorySlotDescription firstSource, InventorySlotDescription secondDestination, int entityId, InventorySlotDescription secondSource, InventorySlotDescription firstDestination)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
