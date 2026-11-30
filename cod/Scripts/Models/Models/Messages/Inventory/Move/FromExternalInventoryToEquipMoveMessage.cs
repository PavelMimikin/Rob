using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromExternalInventoryToEquipMoveMessage : InventoryMoveMessage
	{
		public FromExternalInventoryToEquipMoveMessage(int entityId, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
