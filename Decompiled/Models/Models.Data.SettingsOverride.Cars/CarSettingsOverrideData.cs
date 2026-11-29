using Framework.Replication.Data;
using Models.Data.SettingsOverride.Vehicles;

namespace Models.Data.SettingsOverride.Cars;

public class CarSettingsOverrideData : CompositeData
{
	public VehicleSuspensionSettingsOverrideData Suspension { get; }

	public CarTireFrictionSettingsOverrideData TireFriction { get; }

	public CarSteeringSettingsOverrideData Steering { get; }

	public CarTransmissionSettingsOverrideData Transmission { get; }

	public CarPhysicsDragSettingsOverrideData PhysicsDrag { get; }

	public CarBurnoutSettingsOverrideData Burnout { get; }

	public VehicleEngineSettingsOverrideData Engine { get; }

	public CarUpgradesSettingsOverrideData Upgrades { get; }
}
