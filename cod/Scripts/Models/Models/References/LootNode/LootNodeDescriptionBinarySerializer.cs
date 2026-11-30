using Framework.Core.BinaryStream;

namespace Models.References.LootNode
{
	public static class LootNodeDescriptionBinarySerializer
	{
		public static void WriteLootNodeDescription(this IBinaryWriteStream stream0, LootNodeDescription value)
		{
		}

		public static bool TryReadLootNodeDescription(this IBinaryReadStream stream0, out LootNodeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
