using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;

namespace Models.References.LootNode
{
	public static class LocationLootNodeDescriptionBinarySerializer
	{
		public static void WriteLocationLootNodeDescription(this IBinaryWriteStream stream0, LocationLootNodeDescription value)
		{
		}

		public static bool TryReadLocationLootNodeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<LootNodeDescription> LootNodeDescriptionEnum, ReadOnlyEnum<LootNodeLootDescription> LootNodeLootDescriptionEnum, out LocationLootNodeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
