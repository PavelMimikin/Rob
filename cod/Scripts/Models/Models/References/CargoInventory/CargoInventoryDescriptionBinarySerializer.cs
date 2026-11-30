using Framework.Core.BinaryStream;

namespace Models.References.CargoInventory
{
	public static class CargoInventoryDescriptionBinarySerializer
	{
		public static void WriteCargoInventoryDescription(this IBinaryWriteStream stream0, CargoInventoryDescription value)
		{
		}

		public static bool TryReadCargoInventoryDescription(this IBinaryReadStream stream0, out CargoInventoryDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
