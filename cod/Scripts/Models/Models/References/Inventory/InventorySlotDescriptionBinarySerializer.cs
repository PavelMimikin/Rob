using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class InventorySlotDescriptionBinarySerializer
	{
		public static void WriteInventorySlotDescription(this IBinaryWriteStream stream0, InventorySlotDescription value)
		{
		}

		public static bool TryReadInventorySlotDescription(this IBinaryReadStream stream0, out InventorySlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
