using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Models.PrimitiveModel;
using Models.References.CargoProductionWorkbench;

namespace Models.Models.CargoProductionWorkbenchUpgrades;

public class CargoProductionWorkbenchUpgradesModel
{
	private readonly Dictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription>> _resultWeights;

	public ReadOnly.Dictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription>> ResultWeights { get; }

	public CargoProductionWorkbenchUpgradesModel(CargoProductionWorkbenchDescription description, CargoProductionWorkbenchUpgradesData data)
	{
	}
}
