using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class InventoryCellsSizeDescriptionBinarySerializer
	{
		public static void WriteInventoryCellsSizeDescription(this IBinaryWriteStream stream0, InventoryCellsSizeDescription value)
		{
		}

		public static bool TryReadInventoryCellsSizeDescription(this IBinaryReadStream stream0, out InventoryCellsSizeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
