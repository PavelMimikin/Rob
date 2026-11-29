using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Models.AmmoItems;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public class GroupsInventoryItemsModel
{
	private readonly AmmoItemsModel _ammoItemsModel;

	private readonly Dictionary<InventoryItemDescription, int> _inventoryItemCount;

	private readonly Dictionary<InventoryItemDescription, int> _inventoryItemAmount;

	private readonly Dictionary<InventoryItemType, int> _inventoryTypeCount;

	private readonly Dictionary<IInventorySlotModel, (InventoryItemDescription Item, int Amount)> _inventorySlotData;

	public ReadOnly.Dictionary<InventoryItemDescription, int> InventoryItemAmount { get; }

	public void Add(IInventorySlotModel slot)
	{
	}

	private void AddItem(InventoryItemDescription item, int amount)
	{
	}

	private void AddAmountItem(InventoryItemDescription item, int amount)
	{
	}

	private void AddCountItem(InventoryItemDescription item)
	{
	}

	private void AddCountType(InventoryItemType type)
	{
	}

	public void Remove(IInventorySlotModel slot)
	{
	}

	private void RemoveItem(InventoryItemDescription item, int amount)
	{
	}

	private void RemoveAmountItem(InventoryItemDescription item, int amount)
	{
	}

	private void RemoveCountItem(InventoryItemDescription item)
	{
	}

	private void RemoveCountType(InventoryItemType type)
	{
	}

	public bool HasItem(InventoryItemDescription item)
	{
		return false;
	}

	public int GetItemAmount(InventoryItemDescription item)
	{
		return 0;
	}

	public int GetItemAmount(AmmoDescription ammo)
	{
		return 0;
	}
}
