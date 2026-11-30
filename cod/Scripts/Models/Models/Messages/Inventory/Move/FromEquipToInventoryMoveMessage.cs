using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromEquipToInventoryMoveMessage : InventoryMoveMessage
	{
		public FromEquipToInventoryMoveMessage(EquipSlotDescription equipSlot, InventorySlotDescription inventorySlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
