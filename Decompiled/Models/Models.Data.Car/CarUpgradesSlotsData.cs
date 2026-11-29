using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Car.Upgrades;

namespace Models.Data.Car;

public class CarUpgradesSlotsData : CompositeData
{
	public IPrimitiveData<AlarmCarUpgradeDescription> Alarm { get; }

	public IPrimitiveData<PoliceRadioCarUpgradeDescription> PoliceRadio { get; }

	public IPrimitiveData<HornCarUpgradeDescription> Horn { get; }

	public IPrimitiveData<EcuCarUpgradeDescription> ECU { get; }

	public IPrimitiveData<TurbochargerCarUpgradeDescription> Turbocharger { get; }

	public IPrimitiveData<EngineCoolingCarUpgradeDescription> EngineCooling { get; }

	public IPrimitiveData<NitroCarUpgradeDescription> Nitro { get; }

	public IPrimitiveData<SuspensionCarUpgradeDescription> Suspension { get; }

	public IPrimitiveData<SteeringRackCarUpgradeDescription> SteeringRack { get; }

	public ReferenceMapData<TrunkInventoryCarUpgradeSlotDescription, IPrimitiveData<TrunkInventoryCarUpgradeDescription>> TrunkInventorySlots { get; }

	public ReferenceMapData<TrunkCargoInventoryCarUpgradeSlotDescription, IPrimitiveData<TrunkCargoInventoryCarUpgradeDescription>> TrunkCargoInventorySlots { get; }
}
