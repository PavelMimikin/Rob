using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class ExternalInventoryWithExternalInventorySwapMessage : InventorySwapMessage
	{
		public ExternalInventoryWithExternalInventorySwapMessage(int entityId, InventorySlotDescription firstSource, InventorySlotDescription secondDestination, InventorySlotDescription secondSource, InventorySlotDescription firstDestination)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
