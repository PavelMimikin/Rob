using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public class BusySlotsModel
{
	private readonly Dictionary<IInventorySlotModel, InventoryItemCellsSize> _items;

	public ReadOnly.Dictionary<IInventorySlotModel, InventoryItemCellsSize> Items { get; }

	public int BusyCount { get; private set; }

	public bool HasBusySlots => false;

	public void Add(IInventorySlotModel slotModel)
	{
	}

	public void Remove(IInventorySlotModel slotModel)
	{
	}

	public void Clear()
	{
	}
}
