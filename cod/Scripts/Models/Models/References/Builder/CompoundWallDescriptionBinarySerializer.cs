using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.DamageZone;
using Models.References.Door;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;

namespace Models.References.Builder
{
	public static class CompoundWallDescriptionBinarySerializer
	{
		public static void WriteCompoundWallDescription(this IBinaryWriteStream stream0, CompoundWallDescription value)
		{
		}

		public static bool TryReadCompoundWallDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CompoundWallDoorSlotDescription> CompoundWallDoorSlotDescriptionEnum, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> PlotBuildingDefenseSettingsDescriptionEnum, out CompoundWallDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CompoundWallDoorSlotDescription> CompoundWallDoorSlotDescriptionEnum, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, out Lazy<IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
