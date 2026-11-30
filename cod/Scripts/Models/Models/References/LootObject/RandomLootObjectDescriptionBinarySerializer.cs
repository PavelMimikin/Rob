using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;

namespace Models.References.LootObject
{
	public static class RandomLootObjectDescriptionBinarySerializer
	{
		public static void WriteRandomLootObjectDescription(this IBinaryWriteStream stream0, RandomLootObjectDescription value)
		{
		}

		public static bool TryReadRandomLootObjectDescription(this IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, out RandomLootObjectDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
