using Models.References.Inventory;

namespace Models.Messages.Inventory.Swap
{
	public class PocketWithPocketSwapMessage : InventorySwapMessage
	{
		public PocketWithPocketSwapMessage(PocketSlotDescription first, PocketSlotDescription second)
			: base(null, null, null, null, null, 0, null, null, null, null, null, 0)
		{
		}
	}
}
