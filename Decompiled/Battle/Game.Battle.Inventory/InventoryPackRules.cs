using System.Collections.Generic;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public static class InventoryPackRules
{
	private static readonly List<InventorySlotDescription> _result;

	private static bool[,] _slots;

	private static (int x, int y) _size;

	public static IReadOnlyList<InventorySlotDescription> Pack(IEnumerable<InventoryItemCellsSize> items, InventoryCellsSizeDescription size, int startLine, out int lastLine)
	{
		lastLine = default;
		return null;
	}

	private static bool CanAdd(InventoryItemCellsSize itemSize, int startX, int startY, InventoryCellsSizeDescription size, bool[,] slots)
	{
		return false;
	}

	private static void Add(InventoryItemCellsSize itemSize, int startX, int startY, bool[,] slots)
	{
	}

	private static void CheckAndClearSlotLength(int x, int y)
	{
	}
}
