using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Models.Inventory
{
	public static class InventoryPlacement
	{
		private static readonly List<InventoryItem> _items;

		public static bool TryPlaceItemsToInventory(List<InventoryItem> items, IInventoryModel inventoryModelTo, [TupleElementNames(new string[] { null, null, "x", "y" })] List<ValueTuple<InventoryItem, ValueTuple<int, int>>> movedItems = null, List<InventoryItem> skipItems = null)
		{
			return false;
		}

		private static InventoryItem ConvertSlotModelToItem(IInventorySlotModel slotModel)
		{
			return null;
		}

		public static bool TryPlaceItemsPartly(int width, int height, IInventoryModel inventoryModel, [TupleElementNames(new string[] { null, null, "x", "y" })] List<ValueTuple<InventoryItem, ValueTuple<int, int>>> movedItems = null, List<InventoryItem> skipItems = null)
		{
			return false;
		}

		private static int CompareItemsSize(InventoryItem x, InventoryItem y)
		{
			return 0;
		}

		public static bool PlaceItemsGreedy(int width, int height, List<InventoryItem> items, [TupleElementNames(new string[] { null, null, "x", "y" })] List<ValueTuple<InventoryItem, ValueTuple<int, int>>> movedItems = null, List<InventoryItem> skipItems = null, InventoryItem[,] gridDefault = null)
		{
			return false;
		}

		private static bool PlaceFit(InventoryItem item, int width, int height, InventoryItem[,] grid, [TupleElementNames(new string[] { null, null, "x", "y" })] List<ValueTuple<InventoryItem, ValueTuple<int, int>>> movedItems, List<InventoryItem> skipItems)
		{
			return false;
		}

		private static bool CanPlace(int x, int y, InventoryItem item, InventoryItem[,] grid)
		{
			return false;
		}

		private static void SetItem(int x, int y, InventoryItem item, InventoryItem[,] grid, [TupleElementNames(new string[] { null, null, "x", "y" })] List<ValueTuple<InventoryItem, ValueTuple<int, int>>> movedItems)
		{
		}
	}
}
