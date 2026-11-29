using Models.Data.SettingsOverride.Helicopters;
using Models.Models.HelicopterChassisSettingsOverride;
using Models.Models.HelicopterHandlingSettingsOverride;
using Models.Models.VehicleEngineSettingsOverride;
using Models.Models.VehicleSuspensionSettingsOverride;

namespace Models.Models.HelicopterSettingsOverride;

public class HelicopterSettingsOverrideModel
{
	public HelicopterHandlingSettingsOverrideModel Handling { get; }

	public VehicleSuspensionSettingsOverrideModel Suspension { get; }

	public HelicopterChassisSettingsOverrideModel Chassis { get; }

	public VehicleEngineSettingsOverrideModel Engine { get; }

	public HelicopterSettingsOverrideModel(HelicopterSettingsOverrideData data)
	{
	}
}
