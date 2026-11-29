using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Builder;
using Models.References.Car;
using Models.References.Helicopter;
using Models.References.Location;

namespace Game.Global.PlayerPrefsFile;

public class PlayerPrefsPresentationData : CompositeData
{
	public ReferenceMapData<CarSlotDescription, IPrimitiveData<bool>> PresentedCars { get; }

	public ReferenceMapData<HelicopterSlotDescription, IPrimitiveData<bool>> PresentedHelicopters { get; }

	public ReferenceMapData<MainBuildingDescription, IPrimitiveData<bool>> PresentedMainBuildings { get; }

	public ReferenceMapData<OutbuildingDescription, IPrimitiveData<bool>> PresentedOutbuildings { get; }

	public ReferenceMapData<CompoundWallDescription, IPrimitiveData<bool>> PresentedCompoundWalls { get; }

	public ReferenceMapData<LocationDescription, IPrimitiveData<bool>> PresentedLocations { get; }
}
