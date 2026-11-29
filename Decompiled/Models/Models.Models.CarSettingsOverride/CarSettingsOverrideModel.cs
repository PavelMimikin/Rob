using Models.Data.SettingsOverride.Cars;
using Models.Models.CarBurnoutSettingsOverride;
using Models.Models.CarPhysicsDragSettingsOverride;
using Models.Models.CarSteeringSettingsOverride;
using Models.Models.CarTireFrictionSettingsOverride;
using Models.Models.CarTransmissionSettingsOverride;
using Models.Models.CarUpgradesSettingsOverride;
using Models.Models.VehicleEngineSettingsOverride;
using Models.Models.VehicleSuspensionSettingsOverride;

namespace Models.Models.CarSettingsOverride;

public class CarSettingsOverrideModel
{
	public VehicleSuspensionSettingsOverrideModel Suspension { get; }

	public CarTireFrictionSettingsOverrideModel TireFriction { get; }

	public CarSteeringSettingsOverrideModel Steering { get; }

	public CarTransmissionSettingsOverrideModel Transmission { get; }

	public CarPhysicsDragSettingsOverrideModel PhysicsDrag { get; }

	public CarBurnoutSettingsOverrideModel Burnout { get; }

	public VehicleEngineSettingsOverrideModel Engine { get; }

	public CarUpgradesSettingsOverrideModel Upgrades { get; }

	public CarSettingsOverrideModel(CarSettingsOverrideData data)
	{
	}
}
