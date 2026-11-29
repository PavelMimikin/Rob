using System;
using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References.Access;
using Models.References.BreakableCollider;
using Models.References.Camera;
using Models.References.Cargo;
using Models.References.Container;
using Models.References.CumulativeObjects;
using Models.References.Door;
using Models.References.HideObject;
using Models.References.KinematicObject;
using Models.References.Location;
using Models.References.Location.LocationTraders;
using Models.References.LootNode;
using Models.References.LootObject;
using Models.References.SecurityAlarm;
using Models.References.SecurityPanel;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Building;

[BinarySerializable]
public class LocationBuildingDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<BuildingTypeDescription> TypeFunc { get; }

	public BuildingTypeDescription Type => null;

	public Vector3 Position { get; }

	public IReadOnlyList<OBB> Region { get; }

	public Vector3 SpawnPoint { get; }

	public Vector3 SpawnOrientation { get; }

	public OrientedPoint[] VehicleSpawnPoints { get; }

	public long ResetTime { get; }

	public Func<LocationSecurityAlarmDescription> SecurityAlarmFunc { get; }

	public LocationSecurityAlarmDescription SecurityAlarm => null;

	public Func<LocationPanelDescription> SecurityPanelFunc { get; }

	public LocationPanelDescription SecurityPanel => null;

	public Lazy<IReadOnlyList<LocationContainerDescription>> ContainersLazy { get; }

	public IReadOnlyList<LocationContainerDescription> Containers => null;

	public Lazy<IReadOnlyList<LocationDoorDescription>> DoorsLazy { get; }

	public IReadOnlyList<LocationDoorDescription> Doors => null;

	public Lazy<IReadOnlyList<KinematicObjectsControllerEntityDescription>> KinematicObjectsControllersLazy { get; }

	public IReadOnlyList<KinematicObjectsControllerEntityDescription> KinematicObjectsControllers => null;

	public Lazy<IReadOnlyList<BreakableColliderSetDescription>> BreakableColliderSetsLazy { get; }

	public IReadOnlyList<BreakableColliderSetDescription> BreakableColliderSets => null;

	public Lazy<IReadOnlyList<LocationBuildingGroupLootDescription>> GroupLootDescriptionsLazy { get; }

	public IReadOnlyList<LocationBuildingGroupLootDescription> GroupLootDescriptions => null;

	public ReadOnlyEnum<LocationCopEquipBoxDescription> CopEquipBoxes { get; }

	public ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjects { get; }

	public ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjects { get; }

	public ReadOnlyEnum<LocationCameraDescription> Cameras { get; }

	public Lazy<IReadOnlyList<LocationHideObjectDescription>> HideObjectsLazy { get; }

	public IReadOnlyList<LocationHideObjectDescription> HideObjects => null;

	public ReadOnlyEnum<LocationNpcDescription> Npcs { get; }

	public ReadOnlyEnum<LocationLootNodeDescription> LootNodes { get; }

	public ReadOnlyEnum<LocationCumulativeChargerDescription> CumulativeChargers { get; }

	public ReadOnlyEnum<LocationStaticCargoDescription> StaticCargos { get; }

	public ReadOnlyEnum<LocationRandomCargoDescription> RandomCargos { get; }

	public ReadOnlyEnum<LocationAccessEntityDescription> AccessEntities { get; }

	public SafeDoorDescription SafeDoor { get; }

	public SafeClosePanelDescription SafeClosePanel { get; }

	public AABB Aabb { get; }

	public bool HasSafeDoor => false;

	public bool HasSafeClosePanel => false;

	public Lazy<IReadOnlyDictionary<int, LocationAccessEntityDescription>> AccessEntitiesByLockedEntityIdsLazy { get; }

	public IReadOnlyDictionary<int, LocationAccessEntityDescription> AccessEntitiesByLockedEntityIds => null;

	public LocationBuildingDescription(string id, int index, int entityId, Func<BuildingTypeDescription> typeFunc, Vector3 position, IReadOnlyList<OBB> region, Vector3 spawnPoint, Vector3 spawnOrientation, OrientedPoint[] vehicleSpawnPoints, long resetTime, Func<LocationSecurityAlarmDescription> securityAlarmFunc, Func<LocationPanelDescription> securityPanelFunc, Lazy<IReadOnlyList<LocationContainerDescription>> containersLazy, Lazy<IReadOnlyList<LocationDoorDescription>> doorsLazy, Lazy<IReadOnlyList<KinematicObjectsControllerEntityDescription>> kinematicObjectsControllersLazy, Lazy<IReadOnlyList<BreakableColliderSetDescription>> breakableColliderSetsLazy, ReadOnlyEnum<RandomLootObjectDescription> randomLootObjects, ReadOnlyEnum<StaticLootObjectDescription> staticLootObjects, ReadOnlyEnum<LocationCameraDescription> cameras, Lazy<IReadOnlyList<LocationHideObjectDescription>> hideObjectsLazy, ReadOnlyEnum<LocationNpcDescription> npcs, ReadOnlyEnum<LocationLootNodeDescription> lootNodes, Lazy<IReadOnlyList<LocationBuildingGroupLootDescription>> groupLootDescriptionsLazy, ReadOnlyEnum<LocationCopEquipBoxDescription> copEquipBoxes, ReadOnlyEnum<LocationStaticCargoDescription> staticCargos, ReadOnlyEnum<LocationRandomCargoDescription> randomCargos, SafeDoorDescription safeDoor, SafeClosePanelDescription safeClosePanel, ReadOnlyEnum<LocationCumulativeChargerDescription> cumulativeChargers, ReadOnlyEnum<LocationAccessEntityDescription> accessEntities, Lazy<IReadOnlyDictionary<int, LocationAccessEntityDescription>> accessEntitiesByLockedEntityIdsLazy)
		: base(null, 0)
	{
	}

	public static LocationBuildingDescription New(string id, int index, int entityId, BuildingTypeDescription type, Vector3 position, IReadOnlyList<OBB> region, Vector3 spawnPoint, Vector3 spawnOrientation, OrientedPoint[] vehicleSpawnPoints, long resetTime, LocationSecurityAlarmDescription securityAlarm, LocationPanelDescription securityPanel, IReadOnlyList<LocationContainerDescription> containers, IReadOnlyList<LocationDoorDescription> doors, IReadOnlyList<KinematicObjectsControllerEntityDescription> kinematicObjectsControllers, IReadOnlyList<BreakableColliderSetDescription> breakableColliderSets, ReadOnlyEnum<RandomLootObjectDescription> randomLootObjects, ReadOnlyEnum<StaticLootObjectDescription> staticLootObjects, ReadOnlyEnum<LocationCameraDescription> cameras, IReadOnlyList<LocationHideObjectDescription> hideObjects, ReadOnlyEnum<LocationNpcDescription> npcs, ReadOnlyEnum<LocationLootNodeDescription> lootNodes, IReadOnlyList<LocationBuildingGroupLootDescription> groupLootDescriptions, ReadOnlyEnum<LocationCopEquipBoxDescription> copEquipBoxes, ReadOnlyEnum<LocationStaticCargoDescription> staticCargos, ReadOnlyEnum<LocationRandomCargoDescription> randomCargos, SafeDoorDescription safeDoor, SafeClosePanelDescription safeClosePanel, ReadOnlyEnum<LocationCumulativeChargerDescription> cumulativeChargers, ReadOnlyEnum<LocationAccessEntityDescription> accessEntities, IReadOnlyDictionary<int, LocationAccessEntityDescription> lockedEntityIdsByAccessEntities)
	{
		return null;
	}
}
