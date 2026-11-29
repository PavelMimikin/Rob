using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoProductionWorkbench;

[BinarySerializable]
public class CargoProductionWorkbenchResultWeightsUpgradeSlotDescription : MyEnumItem
{
	public Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> TypeFunc { get; }

	public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription Type => null;

	public CargoProductionWorkbenchResultWeightsUpgradeSlotDescription(string id, int index, Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> typeFunc)
		: base(null, 0)
	{
	}
}
