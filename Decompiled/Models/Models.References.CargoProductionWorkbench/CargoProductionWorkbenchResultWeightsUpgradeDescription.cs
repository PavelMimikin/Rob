using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoProductionWorkbench;

[BinarySerializable]
public class CargoProductionWorkbenchResultWeightsUpgradeDescription : MyEnumItem
{
	public Func<InventoryItemDescription> ItemFunc { get; }

	public InventoryItemDescription Item => null;

	public Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> SlotTypeFunc { get; }

	public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription SlotType => null;

	public CargoProductionWorkbenchResultWeightsUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> slotTypeFunc)
		: base(null, 0)
	{
	}
}
