using Models.References.Inventory;

namespace Models.Inventory
{
	public class InventorySearchResult
	{
		public readonly InventorySlotDescription[] Slots;

		public readonly int[] AmountPerSlot;

		public int SlotsCount;

		public int Amount;

		public void Reset()
		{
		}
	}
}
