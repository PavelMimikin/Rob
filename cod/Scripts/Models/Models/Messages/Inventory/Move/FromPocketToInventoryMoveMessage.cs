using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromPocketToInventoryMoveMessage : InventoryMoveMessage
	{
		public FromPocketToInventoryMoveMessage(PocketSlotDescription pocketSlot, InventorySlotDescription inventorySlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
