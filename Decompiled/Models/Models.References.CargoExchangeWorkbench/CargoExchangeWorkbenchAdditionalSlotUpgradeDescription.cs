using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench;

[BinarySerializable]
public class CargoExchangeWorkbenchAdditionalSlotUpgradeDescription : MyEnumItem
{
	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItem => null;

	public int AdditionalSlots { get; }

	public CargoExchangeWorkbenchAdditionalSlotUpgradeDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, int additionalSlots)
		: base(null, 0)
	{
	}
}
