using Framework.Core.BinaryStream;

namespace Models.References.Loot
{
	public static class LootNotificationConfigBinarySerializer
	{
		public static void WriteLootNotificationConfig(this IBinaryWriteStream stream0, LootNotificationConfig value)
		{
		}

		public static bool TryReadLootNotificationConfig(this IBinaryReadStream stream0, out LootNotificationConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
