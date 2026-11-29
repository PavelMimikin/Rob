using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	public CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription SlotType => null;

	public float SpeedupPercent { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	public Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> SlotTypeFunc { get; }

	public CargoOpenWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> slotTypeFunc, float speedupPercent)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetItem()
	{
		return null;
	}
}
