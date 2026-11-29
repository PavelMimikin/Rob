using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchUpgradeDescription : MyEnumItem
{
	public bool IsAdditionalSlot => false;

	public Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotDescriptionFunc { get; }

	public CargoOpenWorkbenchAdditionalSlotUpgradeDescription AdditionalSlotDescription => null;

	public Func<CargoOpenWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc { get; }

	public CargoOpenWorkbenchSpeedupUpgradeDescription SpeedupDescription => null;

	public CargoOpenWorkbenchUpgradeDescription(string id, int index, Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> additionalSlotDescriptionFunc, Func<CargoOpenWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc)
		: base(null, 0)
	{
	}
}
