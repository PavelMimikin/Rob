using System;
using System.Collections.Generic;
using Models.Models.BattleCharacter;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.Models.InventoryStackModel;
using Models.Models.Plot;
using Models.Models.PocketSlotModel;
using Models.Models.PocketsModel;
using Models.References;
using Models.References.Barter;
using Models.References.Inventory;

namespace Models.Inventory
{
	public static class InventoryRules
	{
		private static readonly InventorySearchResult _inventorySearchResult;

		public static bool CheckInventorySpaceToSet(IInventoryModel inventoryModel, InventoryItemDescription item, int index, IInventorySlotModel ignoredSlotModel1, IInventorySlotModel ignoredSlotModel2, int linesDiff)
		{
			return false;
		}

		public static bool CheckInventorySpaceToSet(IInventoryModel inventoryModel, InventoryItemDescription item, int index, HashSet<IInventorySlotModel> ignoredSlotModels, int linesDiff)
		{
			return false;
		}

		public static bool CheckInventoryBoundaries(IInventoryModel inventory, InventoryItemDescription item, int x, int y, int linesDiff)
		{
			return false;
		}

		public static bool CheckInventoryBoundaries(IInventoryModel inventory, IInventoryModel sourceItems, int linesDiff)
		{
			return false;
		}

		public static bool CheckPointInventoryBoundaries(IInventoryModel inventory, int x, int y, int linesDiff)
		{
			return false;
		}

		private static bool CheckInRect(int minX, int minY, int maxX, int maxY, int x, int y)
		{
			return false;
		}

		public static bool CheckSquare(IInventorySlotsModel inventorySlotsModel, int square)
		{
			return false;
		}

		public static bool CheckItemRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, IInventorySlotModel ignoredSlotModel1, IInventorySlotModel ignoredSlotModel2, out int occupiedSlotIndex)
		{
			occupiedSlotIndex = default(int);
			return false;
		}

		public static bool CheckItemRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, HashSet<IInventorySlotModel> ignoredSlotModels, out int occupiedSlotIndex)
		{
			occupiedSlotIndex = default(int);
			return false;
		}

		private static bool CheckItemRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, Func<IInventorySlotModel, bool> isIgnoredFunc, out int occupiedSlotIndex)
		{
			occupiedSlotIndex = default(int);
			return false;
		}

		public static bool CheckInventoryGroupUpperLeftRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, IInventorySlotModel ignoredSlotModel1, IInventorySlotModel ignoredSlotModel2, out int occupiedSlotIndex)
		{
			occupiedSlotIndex = default(int);
			return false;
		}

		public static bool CheckInventoryGroupUpperLeftRectangle(InventoryItemDescription item, int x, int y, IInventoryModel inventoryModel, HashSet<IInventorySlotModel> ignoredSlotModels, out int occupiedSlotIndex)
		{
			occupiedSlotIndex = default(int);
			return false;
		}

		private static bool CheckInventoryRectangleForIntersectedItems(int startX, int endX, int startY, int endY, int x, int y, IInventoryModel inventoryModel, Func<IInventorySlotModel, bool> isIgnoredFunc, out int occupiedSlotIndex)
		{
			occupiedSlotIndex = default(int);
			return false;
		}

		public static bool CheckItemsNotIntersect(InventoryCellsSizeDescription inventoryCellsSizeDescription, InventoryItemCellsSize firstItemCellsSize, int firstIndex, InventoryItemCellsSize secondItemCellsSize, int secondIndex)
		{
			return false;
		}

		private static bool CheckRectanglesNotIntersect(int firstMinX, int firstMinY, int firstMaxX, int firstMaxY, int secondMinX, int secondMinY, int secondMaxX, int secondMaxY)
		{
			return false;
		}

		private static bool IsIgnored(IInventorySlotModel slotModel, IInventorySlotModel ignoredSlotModel1, IInventorySlotModel ignoredSlotModel2)
		{
			return false;
		}

		private static bool IsIgnored(IInventorySlotModel slotModel, HashSet<IInventorySlotModel> ignoredSlotModels)
		{
			return false;
		}

		public static bool CanMoveFromInventorySlot(IInventorySlotModel slotModel, int count, out bool isUnset)
		{
			isUnset = default(bool);
			return false;
		}

		public static bool CanMoveToInventory(IInventoryModel inventoryModel, IInventorySlotModel slotModel, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IInventorySlotModel ignoredSlotModel, int linesDiff, out bool isSet)
		{
			isSet = default(bool);
			return false;
		}

		private static bool CheckStackMergeBoundaries(IInventoryModel inventoryModel, InventoryItemDescription item, int index, int linesDiff)
		{
			return false;
		}

		public static bool CanSwapInventorySlot(IInventoryModel inventoryModel, IInventorySlotModel slotModel, IInventorySlotModel ignoredSlotModel, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, int linesDiff)
		{
			return false;
		}

		public static bool CanSetToLootInventory(IInventorySlotModel slotModel, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoits, out bool isSet)
		{
			isSet = default(bool);
			return false;
		}

		public static bool CanEquip(IEquipSlotModel equipSlotModel, InventoryItemDescription itemDescription, int count, int ammo, int durability, int cumulativePoints)
		{
			return false;
		}

		public static bool CanSwapEquip(IEquipSlotModel equipSlotModel, InventoryItemDescription itemDescription, int count, int ammo, int durability, int cumulativePoints)
		{
			return false;
		}

		public static bool CheckSetEquip(IEquipSlotModel equipSlotModel, InventoryItemDescription itemDescription, int count, int ammo, int durability, int cumulativePoints)
		{
			return false;
		}

		public static bool CanUnequip(IEquipSlotModel equipSlotModel)
		{
			return false;
		}

		public static bool CanMoveToPockets(IPocketSlotModel pocketSlotModel, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet)
		{
			isSet = default(bool);
			return false;
		}

		public static bool CanSwapPocket(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints)
		{
			return false;
		}

		public static bool CanMoveFromPockets(IPocketSlotModel pocketSlotModel, int count, out bool isUnset)
		{
			isUnset = default(bool);
			return false;
		}

		public static bool CheckUnset(IInventoryItemModel itemModel)
		{
			return false;
		}

		private static bool CanMoveToSlot(IInventoryItemModel itemModel, IInventoryStackModel stackModel, InventoryItemDescription item, int count, out bool isSet)
		{
			isSet = default(bool);
			return false;
		}

		private static bool CanMoveFromSlot(IInventoryItemModel itemModel, IInventoryStackModel stackModel, int count, out bool isUnset)
		{
			isUnset = default(bool);
			return false;
		}

		private static bool CheckAmmo(bool isSet, InventoryItemDescription itemDescription, int ammo)
		{
			return false;
		}

		private static bool CheckSetAmmo(InventoryItemDescription itemDescription, int ammo)
		{
			return false;
		}

		private static bool CheckDurability(InventoryItemDescription itemDescription, int durability)
		{
			return false;
		}

		private static bool CheckCumulativePoints(InventoryItemDescription itemDescription, int cumulativePoints)
		{
			return false;
		}

		public static bool CheckPocketsBoundaries(IPocketsModel pocketsModel, int index)
		{
			return false;
		}

		public static bool CheckItemsUnderLine(IInventoryModel inventory, int line)
		{
			return false;
		}

		private static bool CheckItemBetweenLines(InventoryItemDescription item, int y, int line0, int line1)
		{
			return false;
		}

		public static int GetNotEmptyLineCount(IInventoryModel inventory)
		{
			return 0;
		}

		public static bool CheckPocketsEmpty(IPocketsModel pocketsModel, int startIndex)
		{
			return false;
		}

		public static bool CheckResizeInventory(IInventoryModel inventoryModel, int linesDiff)
		{
			return false;
		}

		public static bool CheckResizePockets(IPocketsModel pocketsModel, int pocketsDiff)
		{
			return false;
		}

		public static bool CheckSwapInSameInventory(IInventoryModel inventoryModel, IInventorySlotModel selfModel, InventoryItemDescription selfItem, IInventorySlotModel newSelfModel, InventoryItemDescription otherItem, IInventorySlotModel otherModel, IInventorySlotModel newOtherModel)
		{
			return false;
		}

		public static bool CheckSwapInDifferentInventories(IInventoryModel inventoryModel, IInventorySlotModel slotModel, IInventoryModel storageInventoryModel, InventoryItemDescription selfItem, IInventorySlotModel newSelfSlotModel, InventoryItemDescription otherItem, IInventorySlotModel otherSlotModel, IInventorySlotModel newOtherSlotModel)
		{
			return false;
		}

		public static bool CheckSwapWithEquip(IInventoryModel inventoryModel, IInventorySlotModel slotModel, InventoryItemDescription otherItem, int otherCount, int otherAmmo, int otherDurability, int otherCumulativePoints, IInventorySlotModel otherDestinationSlotModel, IInventoryModel characterInventory, IPocketsModel pocketsModel)
		{
			return false;
		}

		public static bool CheckSwapInventoryWithOther(IInventoryModel inventoryModel, IInventorySlotModel slotModel, InventoryItemDescription otherItem, int otherCount, int otherAmmo, int otherDurability, int otherCumulativePoints, IInventorySlotModel otherSlotModelDestination)
		{
			return false;
		}

		public static void MoveInventoryItems(IInventoryModel fromInventory, IInventoryModel toInventory)
		{
		}

		public static void CollectItemsFromInventory(IInventoryModel inventory, List<InventoryItem> items)
		{
		}

		public static bool MoveItemsToInventory(IInventoryModel inventoryModel, List<InventoryItem> items)
		{
			return false;
		}

		public static bool TryAddItemToInventory(IInventoryModel inventory, InventoryItemDescription item, int stackAmount, int ammo, int durability, int cumulativePoints)
		{
			return false;
		}

		public static void ClearInventory(IInventoryModel inventoryModel)
		{
		}

		public static void ClearInventorySlots(IInventorySlotsModel slots)
		{
		}

		private static void ClearInventorySlot(IInventorySlotModel slotModel)
		{
		}

		public static bool IsEmptySlots(IInventorySlotsModel slots)
		{
			return false;
		}

		public static bool TryFindSlotForItem(IInventoryModel inventoryModel, InventoryItemDescription item, out IInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public static bool TryFindSlotForItem(IInventoryModel inventoryModel, InventoryItemDescription item, HashSet<IInventorySlotModel> ignoredSlots, out IInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public static void ClearEquip(IEquipSlotsModel equipSlotsModel)
		{
		}

		public static void ClearEquipAmmo(IEquipAmmoModel equipAmmoModel)
		{
		}

		public static void ClearPockets(IPocketsModel pocketsModel)
		{
		}

		public static int GetCellSizeFactor(InventoryItemDescription item)
		{
			return 0;
		}

		public static bool CanClaimItemsHere(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel)
		{
			return false;
		}

		private static bool IsClaimItemsAvailableByCharacterRole(BattleCharacterModel battleCharacterModel)
		{
			return false;
		}

		private static bool IsClaimItemsAvailableOnLocation(BattleModeDescription battleMode)
		{
			return false;
		}

		private static bool CanClaimItemsByCharacterPosition(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel)
		{
			return false;
		}

		public static bool CheckItemsForRecipe(IInventoryModel inventory, BarterRecipeDescription recipe, HashSet<IInventorySlotModel> slotsToUnset, Dictionary<IInventorySlotModel, int> slotsToReduceStack)
		{
			return false;
		}

		public static int CountItemsInInventory(IInventoryModel inventory, InventoryItemDescription description)
		{
			return 0;
		}

		public static bool CheckPayItemsPrice(IInventoryModel inventory, InventoryItemsPrice inventoryItemsPrice)
		{
			return false;
		}

		public static bool CheckPayItemPrice(IInventoryModel inventory, InventoryItemWithAmount itemWithAmount, out InventorySearchResult searchResult)
		{
			searchResult = null;
			return false;
		}

		public static bool CheckPayItemPrice(IInventoryModel inventory, InventoryItemDescription item, int amount, out InventorySearchResult searchResult)
		{
			searchResult = null;
			return false;
		}

		public static void PayItemPrice(IInventoryModel inventory, InventorySearchResult searchResult)
		{
		}

		public static void PayItemsPrice(IInventoryModel inventory, InventoryItemsPrice inventoryItemsPrice)
		{
		}

		public static void PayItemPrice(IInventoryModel inventory, InventoryItemWithAmount itemWithAmount)
		{
		}

		public static void PayItemPrice(IInventoryModel inventory, InventoryItemDescription item, int amount)
		{
		}

		public static int GetDefaultAmmo(InventoryItemDescription item)
		{
			return 0;
		}
	}
}
