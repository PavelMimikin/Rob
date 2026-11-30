using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromInventoryToEquipMoveMessage : InventoryMoveMessage
	{
		public FromInventoryToEquipMoveMessage(InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
