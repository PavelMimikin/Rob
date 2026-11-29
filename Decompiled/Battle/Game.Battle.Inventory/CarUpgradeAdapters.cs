using Models.Models.WorldEntities;
using Models.References.Car.Upgrades;
using Models.Utils.Adapters.CarUpgradeAdapter;

namespace Game.Battle.Inventory;

public class CarUpgradeAdapters
{
	public ICarUpgradeReadAdapter<AlarmCarUpgradeDescription> AlarmReadAdapter { get; }

	public ICarUpgradeReadAdapter<PoliceRadioCarUpgradeDescription> PoliceRadioReadAdapter { get; }

	public ICarUpgradeReadAdapter<HornCarUpgradeDescription> HornReadAdapter { get; }

	public ICarUpgradeReadAdapter<EcuCarUpgradeDescription> EcuReadAdapter { get; }

	public ICarUpgradeReadAdapter<TurbochargerCarUpgradeDescription> TurbochargerReadAdapter { get; }

	public ICarUpgradeReadAdapter<EngineCoolingCarUpgradeDescription> EngineCoolingReadAdapter { get; }

	public ICarUpgradeReadAdapter<NitroCarUpgradeDescription> NitroReadAdapter { get; }

	public ICarUpgradeReadAdapter<SuspensionCarUpgradeDescription> SuspensionReadAdapter { get; }

	public ICarUpgradeReadAdapter<SteeringRackCarUpgradeDescription> SteeringRackReadAdapter { get; }

	public ICarUpgradeReadAdapter<TrunkInventoryCarUpgradeDescription> TrunkInventoryReadAdapter { get; }

	public ICarUpgradeReadAdapter<TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventoryReadAdapter { get; }

	public CarUpgradeAdapters(WorldEntitiesModel worldEntitiesModel)
	{
	}
}
