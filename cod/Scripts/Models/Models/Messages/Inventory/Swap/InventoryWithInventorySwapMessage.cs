using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class InventoryWithInventorySwapMessage : InventorySwapMessage
	{
		public InventoryWithInventorySwapMessage(InventorySlotDescription firstSource, InventorySlotDescription secondDestination, InventorySlotDescription secondSource, InventorySlotDescription firstDestination)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
