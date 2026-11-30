using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromInventoryToInventoryMoveMessage : InventoryMoveMessage
	{
		public FromInventoryToInventoryMoveMessage(InventorySlotDescription fromSlot, InventorySlotDescription toSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
