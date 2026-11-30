using Models.References.Inventory;

namespace Models.Models.Cash
{
	public class SmallItemSlotsSearchResult
	{
		public readonly InventorySlotDescription[] Slots;

		public int SlotsCount;

		public int Amount;

		public void Reset()
		{
		}
	}
}
