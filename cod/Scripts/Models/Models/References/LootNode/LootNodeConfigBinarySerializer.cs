using Framework.Core.BinaryStream;

namespace Models.References.LootNode
{
	public static class LootNodeConfigBinarySerializer
	{
		public static void WriteLootNodeConfig(this IBinaryWriteStream stream0, LootNodeConfig value)
		{
		}

		public static bool TryReadLootNodeConfig(this IBinaryReadStream stream0, out LootNodeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
