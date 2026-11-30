using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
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

namespace Models.References.Building
{
	[BinarySerializable]
	public class LocationBuildingDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BuildingTypeDescription> _003CTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CRegion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSpawnPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSpawnOrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OrientedPoint[] _003CVehicleSpawnPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CResetTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationSecurityAlarmDescription> _003CSecurityAlarmFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationPanelDescription> _003CSecurityPanelFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationContainerDescription>> _003CContainersLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationDoorDescription>> _003CDoorsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<KinematicObjectsControllerEntityDescription>> _003CKinematicObjectsControllersLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<BreakableColliderSetDescription>> _003CBreakableColliderSetsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationBuildingGroupLootDescription>> _003CGroupLootDescriptionsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationCopEquipBoxDescription> _003CCopEquipBoxes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<RandomLootObjectDescription> _003CRandomLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<StaticLootObjectDescription> _003CStaticLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationCameraDescription> _003CCameras_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationHideObjectDescription>> _003CHideObjectsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationNpcDescription> _003CNpcs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationLootNodeDescription> _003CLootNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationCumulativeChargerDescription> _003CCumulativeChargers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationStaticCargoDescription> _003CStaticCargos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationRandomCargoDescription> _003CRandomCargos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationAccessEntityDescription> _003CAccessEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SafeDoorDescription _003CSafeDoor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SafeClosePanelDescription _003CSafeClosePanel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AABB _003CAabb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<int, LocationAccessEntityDescription>> _003CAccessEntitiesByLockedEntityIdsLazy_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Func<BuildingTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public BuildingTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> Region
		{
			[CompilerGenerated]
			get
			{
				return _003CRegion_003Ek__BackingField;
			}
		}

		public Vector3 SpawnPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnPoint_003Ek__BackingField;
			}
		}

		public Vector3 SpawnOrientation
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnOrientation_003Ek__BackingField;
			}
		}

		public OrientedPoint[] VehicleSpawnPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSpawnPoints_003Ek__BackingField;
			}
		}

		public long ResetTime
		{
			[CompilerGenerated]
			get
			{
				return _003CResetTime_003Ek__BackingField;
			}
		}

		public Func<LocationSecurityAlarmDescription> SecurityAlarmFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarmFunc_003Ek__BackingField;
			}
		}

		public LocationSecurityAlarmDescription SecurityAlarm
		{
			get
			{
				return null;
			}
		}

		public Func<LocationPanelDescription> SecurityPanelFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityPanelFunc_003Ek__BackingField;
			}
		}

		public LocationPanelDescription SecurityPanel
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<LocationContainerDescription>> ContainersLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CContainersLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationContainerDescription> Containers
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<LocationDoorDescription>> DoorsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationDoorDescription> Doors
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<KinematicObjectsControllerEntityDescription>> KinematicObjectsControllersLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllersLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<KinematicObjectsControllerEntityDescription> KinematicObjectsControllers
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<BreakableColliderSetDescription>> BreakableColliderSetsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliderSetsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<BreakableColliderSetDescription> BreakableColliderSets
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<LocationBuildingGroupLootDescription>> GroupLootDescriptionsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CGroupLootDescriptionsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationBuildingGroupLootDescription> GroupLootDescriptions
		{
			get
			{
				return null;
			}
		}

		public ReadOnlyEnum<LocationCopEquipBoxDescription> CopEquipBoxes
		{
			[CompilerGenerated]
			get
			{
				return _003CCopEquipBoxes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjects_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticLootObjects_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationCameraDescription> Cameras
		{
			[CompilerGenerated]
			get
			{
				return _003CCameras_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<LocationHideObjectDescription>> HideObjectsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjectsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationHideObjectDescription> HideObjects
		{
			get
			{
				return null;
			}
		}

		public ReadOnlyEnum<LocationNpcDescription> Npcs
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcs_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationLootNodeDescription> LootNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationCumulativeChargerDescription> CumulativeChargers
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeChargers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationStaticCargoDescription> StaticCargos
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticCargos_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationRandomCargoDescription> RandomCargos
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomCargos_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationAccessEntityDescription> AccessEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessEntities_003Ek__BackingField;
			}
		}

		public SafeDoorDescription SafeDoor
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeDoor_003Ek__BackingField;
			}
		}

		public SafeClosePanelDescription SafeClosePanel
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeClosePanel_003Ek__BackingField;
			}
		}

		public AABB Aabb
		{
			[CompilerGenerated]
			get
			{
				return _003CAabb_003Ek__BackingField;
			}
		}

		public bool HasSafeDoor
		{
			get
			{
				return false;
			}
		}

		public bool HasSafeClosePanel
		{
			get
			{
				return false;
			}
		}

		public Lazy<IReadOnlyDictionary<int, LocationAccessEntityDescription>> AccessEntitiesByLockedEntityIdsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessEntitiesByLockedEntityIdsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<int, LocationAccessEntityDescription> AccessEntitiesByLockedEntityIds
		{
			get
			{
				return null;
			}
		}

		public LocationBuildingDescription(string id, int index, int entityId, Func<BuildingTypeDescription> typeFunc, Vector3 position, IReadOnlyList<OBB> region, Vector3 spawnPoint, Vector3 spawnOrientation, OrientedPoint[] vehicleSpawnPoints, long resetTime, Func<LocationSecurityAlarmDescription> securityAlarmFunc, Func<LocationPanelDescription> securityPanelFunc, Lazy<IReadOnlyList<LocationContainerDescription>> containersLazy, Lazy<IReadOnlyList<LocationDoorDescription>> doorsLazy, Lazy<IReadOnlyList<KinematicObjectsControllerEntityDescription>> kinematicObjectsControllersLazy, Lazy<IReadOnlyList<BreakableColliderSetDescription>> breakableColliderSetsLazy, ReadOnlyEnum<RandomLootObjectDescription> randomLootObjects, ReadOnlyEnum<StaticLootObjectDescription> staticLootObjects, ReadOnlyEnum<LocationCameraDescription> cameras, Lazy<IReadOnlyList<LocationHideObjectDescription>> hideObjectsLazy, ReadOnlyEnum<LocationNpcDescription> npcs, ReadOnlyEnum<LocationLootNodeDescription> lootNodes, Lazy<IReadOnlyList<LocationBuildingGroupLootDescription>> groupLootDescriptionsLazy, ReadOnlyEnum<LocationCopEquipBoxDescription> copEquipBoxes, ReadOnlyEnum<LocationStaticCargoDescription> staticCargos, ReadOnlyEnum<LocationRandomCargoDescription> randomCargos, SafeDoorDescription safeDoor, SafeClosePanelDescription safeClosePanel, ReadOnlyEnum<LocationCumulativeChargerDescription> cumulativeChargers, ReadOnlyEnum<LocationAccessEntityDescription> accessEntities, Lazy<IReadOnlyDictionary<int, LocationAccessEntityDescription>> accessEntitiesByLockedEntityIdsLazy)
			: base(null, 0)
		{
		}

		public static LocationBuildingDescription New(string id, int index, int entityId, BuildingTypeDescription type, Vector3 position, IReadOnlyList<OBB> region, Vector3 spawnPoint, Vector3 spawnOrientation, OrientedPoint[] vehicleSpawnPoints, long resetTime, LocationSecurityAlarmDescription securityAlarm, LocationPanelDescription securityPanel, IReadOnlyList<LocationContainerDescription> containers, IReadOnlyList<LocationDoorDescription> doors, IReadOnlyList<KinematicObjectsControllerEntityDescription> kinematicObjectsControllers, IReadOnlyList<BreakableColliderSetDescription> breakableColliderSets, ReadOnlyEnum<RandomLootObjectDescription> randomLootObjects, ReadOnlyEnum<StaticLootObjectDescription> staticLootObjects, ReadOnlyEnum<LocationCameraDescription> cameras, IReadOnlyList<LocationHideObjectDescription> hideObjects, ReadOnlyEnum<LocationNpcDescription> npcs, ReadOnlyEnum<LocationLootNodeDescription> lootNodes, IReadOnlyList<LocationBuildingGroupLootDescription> groupLootDescriptions, ReadOnlyEnum<LocationCopEquipBoxDescription> copEquipBoxes, ReadOnlyEnum<LocationStaticCargoDescription> staticCargos, ReadOnlyEnum<LocationRandomCargoDescription> randomCargos, SafeDoorDescription safeDoor, SafeClosePanelDescription safeClosePanel, ReadOnlyEnum<LocationCumulativeChargerDescription> cumulativeChargers, ReadOnlyEnum<LocationAccessEntityDescription> accessEntities, IReadOnlyDictionary<int, LocationAccessEntityDescription> lockedEntityIdsByAccessEntities)
		{
			return null;
		}
	}
}
