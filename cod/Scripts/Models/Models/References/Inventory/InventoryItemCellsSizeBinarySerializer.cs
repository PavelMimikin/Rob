using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class InventoryItemCellsSizeBinarySerializer
	{
		public static void WriteInventoryItemCellsSize(this IBinaryWriteStream stream0, InventoryItemCellsSize value)
		{
		}

		public static bool TryReadInventoryItemCellsSize(this IBinaryReadStream stream0, out InventoryItemCellsSize value0)
		{
			value0 = default(InventoryItemCellsSize);
			return false;
		}
	}
}
