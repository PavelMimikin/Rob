using Models.References.Inventory;

namespace Models.Models.InventoryLootBuffer
{
	public class LootInventoryItem
	{
		public InventoryItemDescription Item { get; private set; }

		public int StackAmount { get; private set; }

		public int AmmoOrArmor { get; private set; }

		public int Durability { get; private set; }

		public int CumulativePoints { get; private set; }

		public LootInventoryItem(InventoryItemDescription item, int stackAmount, int ammoOrArmor, int durability, int cumulativePoints)
		{
		}

		public void ChangeStackAmount(int amount)
		{
		}

		public void Swap(LootInventoryItem inventoryItem)
		{
		}
	}
}
