using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.SecurityAlarm;

namespace Models.References.Container
{
	public static class LocationContainerDescriptionBinarySerializer
	{
		public static void WriteLocationContainerDescription(this IBinaryWriteStream stream0, LocationContainerDescription value)
		{
		}

		public static bool TryReadLocationContainerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<ContainerDescription> ContainerDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, out LocationContainerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
