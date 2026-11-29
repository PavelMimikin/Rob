using System.Collections.Generic;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.PrimitiveModel;
using Models.References.CargoOpenWorkbench;

namespace Models.Models.CargoOpenWorkbenchUpgrades;

public class CargoOpenWorkbenchUpgradesModel
{
	public IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlots { get; }

	public IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription>> SpeedupSlots { get; }

	public CargoOpenWorkbenchUpgradesModel(CargoOpenWorkbenchDescription description, CargoOpenWorkbenchUpgradesData data)
	{
	}
}
