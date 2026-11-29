using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench;

[BinarySerializable]
public class CargoExchangeWorkbenchUpgradeDescription : MyEnumItem
{
	public Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc { get; }

	public CargoExchangeWorkbenchSpeedupUpgradeDescription SpeedupDescription => null;

	public Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotFunc { get; }

	public CargoExchangeWorkbenchAdditionalSlotUpgradeDescription AdditionalSlot => null;

	public CargoExchangeWorkbenchUpgradeDescription(string id, int index, Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc, Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> additionalSlotFunc)
		: base(null, 0)
	{
	}
}
