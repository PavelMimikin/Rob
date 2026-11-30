using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class EquipWithEquipSwapMessage : InventorySwapMessage
	{
		public EquipWithEquipSwapMessage(EquipSlotDescription first, EquipSlotDescription second)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
