using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Settlement
{
	public static class EvictConfigBinarySerializer
	{
		public static void WriteEvictConfig(this IBinaryWriteStream stream0, EvictConfig value)
		{
		}

		public static bool TryReadEvictConfig(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out EvictConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
