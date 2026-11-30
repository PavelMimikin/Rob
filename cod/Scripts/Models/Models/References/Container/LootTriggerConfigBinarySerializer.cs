using Framework.Core.BinaryStream;

namespace Models.References.Container
{
	public static class LootTriggerConfigBinarySerializer
	{
		public static void WriteLootTriggerConfig(this IBinaryWriteStream stream0, LootTriggerConfig value)
		{
		}

		public static bool TryReadLootTriggerConfig(this IBinaryReadStream stream0, out LootTriggerConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
