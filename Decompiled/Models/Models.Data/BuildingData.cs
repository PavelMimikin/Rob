using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References;
using Models.References.Access;
using Models.References.Building;
using Models.References.Camera;
using Models.References.Cargo;
using Models.References.CumulativeObjects;
using Models.References.Location.LocationTraders;
using Models.References.LootNode;
using Models.References.LootObject;

namespace Models.Data;

public class BuildingData : CompositeData
{
	public LocationBuildingDescription Description { get; }

	public IPrimitiveData<long> ResetTs { get; }

	public IPrimitiveData<int> ResetEmptyAttempts { get; }

	public ReferenceMapData<LocationCopEquipBoxDescription, IPrimitiveData<bool>> CopEquipBoxes { get; }

	public ReferenceMapData<RandomLootObjectDescription, RandomLootObjectData> RandomLootObjects { get; }

	public ReferenceMapData<StaticLootObjectDescription, IPrimitiveData<bool>> StaticLootObjects { get; }

	public ReferenceMapData<LocationCameraDescription, CameraData> Cameras { get; }

	public ReferenceMapData<LocationNpcDescription, VigilantNpcData> VigilantNpcs { get; }

	public ReferenceMapData<LocationLootNodeDescription, LootNodeData> LootNodes { get; }

	public ReferenceMapData<LocationCumulativeChargerDescription, CumulativeChargerData> CumulativeChargers { get; }

	public ReferenceMapData<LocationStaticCargoDescription, IPrimitiveData<bool>> StaticCargos { get; }

	public ReferenceMapData<LocationRandomCargoDescription, RandomCargoData> RandomCargos { get; }

	public ReferenceMapData<LocationAccessEntityDescription, AccessEntityData> AccessEntities { get; }

	public SafeDoorData SafeDoor { get; }

	public SafeClosePanelData SafeClosePanel { get; }

	public IPrimitiveData<long> AlarmTs { get; }

	public IPrimitiveData<bool> IsAlarm { get; }

	public IPrimitiveData<bool> IsHackedSecurityPanel { get; }

	public BuildingData(LocationBuildingDescription description)
	{
	}
}
