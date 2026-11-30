using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References
{
	public static class InventoryItemsPriceBinarySerializer
	{
		public static void WriteInventoryItemsPrice(this IBinaryWriteStream stream0, InventoryItemsPrice value)
		{
		}

		public static bool TryReadInventoryItemsPrice(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out InventoryItemsPrice value0)
		{
			value0 = null;
			return false;
		}
	}
}
