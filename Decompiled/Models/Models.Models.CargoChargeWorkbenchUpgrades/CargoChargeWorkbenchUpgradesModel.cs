using Framework.Core.Collections;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.References.CargoChargeWorkbench;

namespace Models.Models.CargoChargeWorkbenchUpgrades;

public class CargoChargeWorkbenchUpgradesModel
{
	public ReadOnly.Dictionary<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, CargoChargeWorkbenchSpeedupUpgradeModel> Speedup { get; }

	public CargoChargeWorkbenchUpgradesModel(CargoChargeWorkbenchDescription description, CargoChargeWorkbenchUpgradesData data)
	{
	}
}
