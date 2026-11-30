using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromExternalInventoryToPocketMoveMessage : InventoryMoveMessage
	{
		public FromExternalInventoryToPocketMoveMessage(int entityId, InventorySlotDescription inventorySlot, PocketSlotDescription pocketSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
