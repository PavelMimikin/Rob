using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.RobberAuthority;

namespace Models.References.Container
{
	public static class LootTriggerDescriptionBinarySerializer
	{
		public static void WriteLootTriggerDescription(this IBinaryWriteStream stream0, LootTriggerDescription value)
		{
		}

		public static bool TryReadLootTriggerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevelDescriptionEnum, out LootTriggerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
