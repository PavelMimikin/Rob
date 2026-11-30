using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Inventory
{
	public static class InventoryItemWithAmountBinarySerializer
	{
		public static void WriteInventoryItemWithAmount(this IBinaryWriteStream stream0, InventoryItemWithAmount value)
		{
		}

		public static bool TryReadInventoryItemWithAmount(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out InventoryItemWithAmount value0)
		{
			value0 = null;
			return false;
		}
	}
}
