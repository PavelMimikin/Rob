using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromPocketToPocketMoveMessage : InventoryMoveMessage
	{
		public FromPocketToPocketMoveMessage(PocketSlotDescription fromSlot, PocketSlotDescription toSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
