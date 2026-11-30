using Framework.Core.BinaryStream;

namespace Models.References.Container
{
	public static class LootConfigBinarySerializer
	{
		public static void WriteLootConfig(this IBinaryWriteStream stream0, LootConfig value)
		{
		}

		public static bool TryReadLootConfig(this IBinaryReadStream stream0, out LootConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
