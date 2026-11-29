using System.Collections.Generic;
using Models.Models.EquipSlotModel;
using Models.Models.InventorySlotModel;
using Models.Models.PocketSlotModel;
using Models.Utils.Collections;

namespace Game.Battle.Inventory.RestrictedCells;

public class RestrictedCellsModel
{
	private readonly Dictionary<IInventorySlotModel, bool> _inventoryRestrictedSlots;

	private readonly Dictionary<IEquipSlotModel, bool> _equipRestrictedSlots;

	private readonly Dictionary<IPocketSlotModel, bool> _pocketRestrictedSlots;

	public ReadOnlyDictionaryNonAlloc<IInventorySlotModel, bool> InventoryRestrictedSlots { get; }

	public ReadOnlyDictionaryNonAlloc<IEquipSlotModel, bool> EquipRestrictedSlots { get; }

	public ReadOnlyDictionaryNonAlloc<IPocketSlotModel, bool> PocketRestrictedSlots { get; }

	public void SetInventorySlot(IInventorySlotModel inventorySlotModel, bool isActive)
	{
	}

	public void SetEquipSlot(IEquipSlotModel inventorySlotModel, bool isActive)
	{
	}

	public void SetPocketSlot(IPocketSlotModel inventorySlotModel, bool isActive)
	{
	}

	public void Clear()
	{
	}

	private void SetSlot<T>(Dictionary<T, bool> dictionary, T inventorySlotModel, bool isActive)
	{
	}
}
