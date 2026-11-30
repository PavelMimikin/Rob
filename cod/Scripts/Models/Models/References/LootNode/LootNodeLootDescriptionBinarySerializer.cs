using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.LootNode
{
	public static class LootNodeLootDescriptionBinarySerializer
	{
		public static void WriteLootNodeLootDescription(this IBinaryWriteStream stream0, LootNodeLootDescription value)
		{
		}

		public static bool TryReadLootNodeLootDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out LootNodeLootDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
