using Framework.Core.BinaryStream;

namespace Models.References.CargoInventory
{
	public static class CargoInventorySlotDescriptionBinarySerializer
	{
		public static void WriteCargoInventorySlotDescription(this IBinaryWriteStream stream0, CargoInventorySlotDescription value)
		{
		}

		public static bool TryReadCargoInventorySlotDescription(this IBinaryReadStream stream0, out CargoInventorySlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
