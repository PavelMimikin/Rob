using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class ExternalInventoryWithEquipSwapMessage : InventorySwapMessage
	{
		public ExternalInventoryWithEquipSwapMessage(int entityId, InventorySlotDescription secondSource, InventorySlotDescription firstDestination, EquipSlotDescription equipSlot)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
