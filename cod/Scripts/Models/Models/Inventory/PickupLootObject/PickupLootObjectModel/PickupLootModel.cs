using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.References.Inventory;

namespace Models.Inventory.PickupLootObject.PickupLootObjectModel
{
	public class PickupLootModel
	{
		private readonly bool[] _inventoryMask;

		public bool TryFindInventorySlotForSingleItem(InventoryItemDescription item, IInventoryModel inventoryModel, PickupLootResult pickupLootResult)
		{
			return false;
		}

		private bool FindInventorySlotForSingleItem(bool[] inventoryMask, InventoryItemDescription item, int slotsCount, IInventoryModel inventoryModel, PickupLootResult pickupLootResult)
		{
			return false;
		}

		private bool CheckMaskForItem(bool[] inventoryMask, int x, int y, InventoryItemDescription item, InventoryCellsSizeDescription inventoryCellsSizeDescription)
		{
			return false;
		}

		public int TryFindPocketsForItem(InventoryItemDescription item, int amount, IPocketsModel pockets, PickupLootResult pickupLootResult)
		{
			return 0;
		}

		public int TryFindSlotsForStackableItem(InventoryItemDescription item, int amount, IInventoryModel inventoryModel, PickupLootResult pickupLootResult)
		{
			return 0;
		}

		private int FindSlotsForStackableItem(InventoryItemDescription item, int amount, IInventoryModel inventoryModel, bool[] inventoryMask, PickupLootResult pickupLootResult)
		{
			return 0;
		}
	}
}
