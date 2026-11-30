using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Access;
using Models.References.BreakableCollider;
using Models.References.Camera;
using Models.References.Cargo;
using Models.References.Container;
using Models.References.CumulativeObjects;
using Models.References.Door;
using Models.References.HideObject;
using Models.References.KinematicObject;
using Models.References.Location.LocationTraders;
using Models.References.LootNode;
using Models.References.LootObject;
using Models.References.SecurityAlarm;
using Models.References.SecurityPanel;
using Models.References.Trader;
using Models.References.VigilantNpc;

namespace Models.References.Building
{
	public static class LocationBuildingDescriptionBinarySerializer
	{
		public static void WriteLocationBuildingDescription(this IBinaryWriteStream stream0, LocationBuildingDescription value)
		{
		}

		public static bool TryReadLocationBuildingDescription(this IBinaryReadStream stream0, ReadOnlyEnum<AccessEntityDescription> AccessEntityDescriptionEnum, ReadOnlyEnum<BreakableColliderSetDescription> BreakableColliderSetDescriptionEnum, ReadOnlyEnum<BuildingTypeDescription> BuildingTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CumulativeChargerDescription> CumulativeChargerDescriptionEnum, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, ReadOnlyEnum<LocationDoorDescription> LocationDoorDescriptionEnum, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, ReadOnlyEnum<LocationPanelDescription> LocationPanelDescriptionEnum, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<LootNodeDescription> LootNodeDescriptionEnum, ReadOnlyEnum<LootNodeLootDescription> LootNodeLootDescriptionEnum, ReadOnlyEnum<LootObjectItemDescription> LootObjectItemDescriptionEnum, ReadOnlyEnum<NPCDescription> NPCDescriptionEnum, ReadOnlyEnum<PhysicsCameraDescription> PhysicsCameraDescriptionEnum, ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptionEnum, ReadOnlyEnum<VigilantNpcDescription> VigilantNpcDescriptionEnum, out LocationBuildingDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, out Lazy<IReadOnlyList<LocationContainerDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationDoorDescription> LocationDoorDescriptionEnum, out Lazy<IReadOnlyList<LocationDoorDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, out Lazy<IReadOnlyList<KinematicObjectsControllerEntityDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderSetDescription> BreakableColliderSetDescriptionEnum, out Lazy<IReadOnlyList<BreakableColliderSetDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, out Lazy<IReadOnlyList<LocationHideObjectDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, out Lazy<IReadOnlyList<LocationBuildingGroupLootDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationAccessEntityDescription> LocationAccessEntityDescriptionEnum, out Lazy<IReadOnlyDictionary<int, LocationAccessEntityDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
