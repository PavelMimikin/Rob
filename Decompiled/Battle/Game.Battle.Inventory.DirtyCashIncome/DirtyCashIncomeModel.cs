using System.Collections.Generic;
using Models.Models.InventorySlotModel;
using Models.Utils.Collections;

namespace Game.Battle.Inventory.DirtyCashIncome;

public class DirtyCashIncomeModel
{
	private readonly Dictionary<IInventorySlotModel, (int amount, long tsToCanShow)> _newInventoryItems;

	private readonly Queue<(long endTickIndex, IInventorySlotModel slot, int addedAmount)> _itemsToAdd;

	public ReadOnlyDictionaryNonAlloc<IInventorySlotModel, (int amount, long tsToCanShow)> NewInventoryItems { get; }

	public long Peek => 0L;

	public int Count => 0;

	public void Add(long endTickIndex, IInventorySlotModel slot, int amount)
	{
	}

	public void ReleaseByTime(long tsToCanShow)
	{
	}

	public void RemoveNewInventoryItem(IInventorySlotModel slotModel)
	{
	}
}
