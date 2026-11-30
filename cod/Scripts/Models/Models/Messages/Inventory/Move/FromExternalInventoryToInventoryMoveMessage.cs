using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromExternalInventoryToInventoryMoveMessage : InventoryMoveMessage
	{
		public FromExternalInventoryToInventoryMoveMessage(int entityId, InventorySlotDescription fromSlot, InventorySlotDescription toSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
