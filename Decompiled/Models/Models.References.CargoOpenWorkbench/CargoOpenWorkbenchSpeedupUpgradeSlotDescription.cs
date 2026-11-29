using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchSpeedupUpgradeSlotDescription : MyEnumItem
{
	public Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> TypeFunc { get; }

	public CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription Type => null;

	public CargoOpenWorkbenchSpeedupUpgradeSlotDescription(string id, int index, Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> typeFunc)
		: base(null, 0)
	{
	}
}
