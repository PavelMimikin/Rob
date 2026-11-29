using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoChargeWorkbench;

[BinarySerializable]
public class CargoChargeWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	public Func<InventoryItemDescription> ItemFunc { get; }

	public InventoryItemDescription Item => null;

	public Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> SlotTypeFunc { get; }

	public CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription SlotType => null;

	public float SpeedupPercent { get; }

	public CargoChargeWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> slotTypeFunc, float speedupPercent)
		: base(null, 0)
	{
	}
}
