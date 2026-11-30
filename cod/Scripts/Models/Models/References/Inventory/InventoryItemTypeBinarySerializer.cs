using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class InventoryItemTypeBinarySerializer
	{
		public static void WriteInventoryItemType(this IBinaryWriteStream stream, InventoryItemType value)
		{
		}

		public static bool TryReadInventoryItemType(this IBinaryReadStream stream, out InventoryItemType value)
		{
			value = default(InventoryItemType);
			return false;
		}
	}
}
