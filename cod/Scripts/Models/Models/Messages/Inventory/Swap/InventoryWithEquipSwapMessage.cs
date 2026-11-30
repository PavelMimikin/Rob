using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class InventoryWithEquipSwapMessage : InventorySwapMessage
	{
		public InventoryWithEquipSwapMessage(InventorySlotDescription inventorySource, InventorySlotDescription inventoryDestination, EquipSlotDescription equipSlot)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
