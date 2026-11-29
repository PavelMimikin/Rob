using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public class ChangedSlotsInventoryModel
{
	private readonly List<IInventorySlotModel> _slotsWithAddedItems;

	private readonly List<(IInventorySlotModel slot, InventoryItemDescription wasValue)> _slotsWithRemovedItems;

	public readonly ReadOnly.List<IInventorySlotModel> SlotsWithAddedItems;

	public readonly ReadOnly.List<(IInventorySlotModel slot, InventoryItemDescription wasValue)> SlotsWithRemovedItems;

	public void Clear()
	{
	}

	public void Add(IInventorySlotModel slot)
	{
	}

	public void Remove(IInventorySlotModel slot, InventoryItemDescription wasValue)
	{
	}
}
