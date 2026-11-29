using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.SettingsOverride.Cars;
using Models.Data.SettingsOverride.Helicopters;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Data.SettingsOverride;

public class WorldSettingsOverrideData : CompositeData
{
	public ReferenceMapData<CarDescription, CarSettingsOverrideData> Cars { get; }

	public ReferenceMapData<HelicopterDescription, HelicopterSettingsOverrideData> Helicopters { get; }
}
