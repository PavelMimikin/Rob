using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoChargeWorkbench;

[BinarySerializable]
public class CargoChargeWorkbenchSpeedupUpgradeSlotDescription : MyEnumItem
{
	public Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> TypeFunc { get; }

	public CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription Type => null;

	public CargoChargeWorkbenchSpeedupUpgradeSlotDescription(string id, int index, Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> typeFunc)
		: base(null, 0)
	{
	}
}
