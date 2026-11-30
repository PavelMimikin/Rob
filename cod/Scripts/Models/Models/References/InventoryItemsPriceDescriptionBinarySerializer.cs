using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References
{
	public static class InventoryItemsPriceDescriptionBinarySerializer
	{
		public static void WriteInventoryItemsPriceDescription(this IBinaryWriteStream stream0, InventoryItemsPriceDescription value)
		{
		}

		public static bool TryReadInventoryItemsPriceDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out InventoryItemsPriceDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
