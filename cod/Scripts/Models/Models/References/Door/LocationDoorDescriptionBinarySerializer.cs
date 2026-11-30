using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Achievement;
using Models.References.Container;
using Models.References.GrandHeist;
using Models.References.Inventory;
using Models.References.SecurityAlarm;

namespace Models.References.Door
{
	public static class LocationDoorDescriptionBinarySerializer
	{
		public static void WriteLocationDoorDescription(this IBinaryWriteStream stream0, LocationDoorDescription value)
		{
		}

		public static bool TryReadLocationDoorDescription(this IBinaryReadStream stream0, ReadOnlyEnum<AchievementDescription> AchievementDescriptionEnum, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, ReadOnlyEnum<GrandHeistDescription> GrandHeistDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<UnlockStateDescription> UnlockStateDescriptionEnum, out LocationDoorDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
