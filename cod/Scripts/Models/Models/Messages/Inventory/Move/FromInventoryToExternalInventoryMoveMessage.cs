using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromInventoryToExternalInventoryMoveMessage : InventoryMoveMessage
	{
		public FromInventoryToExternalInventoryMoveMessage(InventorySlotDescription fromSlot, int entityId, InventorySlotDescription toSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
