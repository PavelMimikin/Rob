using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromEquipToExternalInventoryMoveMessage : InventoryMoveMessage
	{
		public FromEquipToExternalInventoryMoveMessage(EquipSlotDescription fromSlot, int entityId, InventorySlotDescription inventorySlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
