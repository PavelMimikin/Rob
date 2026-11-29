using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchAdditionalSlotUpgradeDescription : MyEnumItem
{
	public Func<InventoryItemDescription> ItemFunc { get; }

	public CargoOpenWorkbenchAdditionalSlotUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetItem()
	{
		return null;
	}
}
