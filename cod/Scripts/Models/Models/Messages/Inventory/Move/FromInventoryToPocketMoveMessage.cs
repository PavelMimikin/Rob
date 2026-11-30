using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromInventoryToPocketMoveMessage : InventoryMoveMessage
	{
		public FromInventoryToPocketMoveMessage(InventorySlotDescription inventorySlot, PocketSlotDescription pocketSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
