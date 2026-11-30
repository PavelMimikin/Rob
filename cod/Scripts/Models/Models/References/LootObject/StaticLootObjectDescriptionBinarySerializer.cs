using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;

namespace Models.References.LootObject
{
	public static class StaticLootObjectDescriptionBinarySerializer
	{
		public static void WriteStaticLootObjectDescription(this IBinaryWriteStream stream0, StaticLootObjectDescription value)
		{
		}

		public static bool TryReadStaticLootObjectDescription(this IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<LootObjectItemDescription> LootObjectItemDescriptionEnum, out StaticLootObjectDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
