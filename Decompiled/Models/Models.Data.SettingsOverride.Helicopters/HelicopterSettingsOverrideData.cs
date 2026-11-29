using Framework.Replication.Data;
using Models.Data.SettingsOverride.Vehicles;

namespace Models.Data.SettingsOverride.Helicopters;

public class HelicopterSettingsOverrideData : CompositeData
{
	public HelicopterHandlingSettingsOverrideData Handling { get; }

	public VehicleSuspensionSettingsOverrideData Suspension { get; }

	public HelicopterChassisSettingsOverrideData Chassis { get; }

	public VehicleEngineSettingsOverrideData Engine { get; }
}
