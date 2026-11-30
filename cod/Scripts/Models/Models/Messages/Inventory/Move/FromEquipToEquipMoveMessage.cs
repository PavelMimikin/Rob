using Models.References.Inventory;

namespace Models.Messages.Inventory.Move
{
	public class FromEquipToEquipMoveMessage : InventoryMoveMessage
	{
		public FromEquipToEquipMoveMessage(EquipSlotDescription fromSlot, EquipSlotDescription toSlot, int count)
			: base(null, null, null, null, 0, 0, null, null, null, null, 0)
		{
		}
	}
}
