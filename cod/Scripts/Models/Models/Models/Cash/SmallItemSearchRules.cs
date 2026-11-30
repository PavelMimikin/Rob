using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Models.Models.Cash
{
	public static class SmallItemSearchRules
	{
		private static readonly bool[] _occupiedSlots;

		private static readonly InventorySlotDescription[] _emptySlots;

		private static int _emptySlotsCount;

		public static bool CheckInventoryHasPlaceForItem(IInventoryModel inventoryModel, InventoryItemDescription checkingItem)
		{
			return false;
		}

		private static bool CanPlaceItemInSlot(int slotIndex, IInventoryModel inventoryModel, InventoryItemDescription checkingItem)
		{
			return false;
		}

		public static bool TryFindInventorySlotsForItem(int requestedAmount, IInventoryModel inventoryModel, InventoryItemDescription checkingItem, SmallItemSlotsSearchResult searchResult)
		{
			return false;
		}

		public static void AddItems(IInventoryModel inventoryModel, InventoryItemDescription checkingItem, SmallItemSlotsSearchResult searchResult)
		{
		}

		private static int CountSlotItemAmountToPlace(int slotIndex, int restAmount, IInventoryModel inventoryModel, InventoryItemDescription checkingItem, out bool isEmptySlot)
		{
			isEmptySlot = default(bool);
			return 0;
		}

		private static void UpdateOccupiedSlots(int itemSlotIndex, InventoryItemCellsSize itemCellsSize, InventoryCellsSizeDescription inventoryCellsSizeDescription)
		{
		}

		private static void ClearOccupiedSlots(int inventorySlotsCount)
		{
		}

		private static int AddAmountToSlot(IInventorySlotModel inventorySlotModel, InventoryItemDescription checkingItem, int restAmount)
		{
			return 0;
		}
	}
}
