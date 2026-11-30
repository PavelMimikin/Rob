using Framework.Core.BinaryStream;

namespace Models.References.Cargo
{
	public static class CargoInventoryConfigBinarySerializer
	{
		public static void WriteCargoInventoryConfig(this IBinaryWriteStream stream0, CargoInventoryConfig value)
		{
		}

		public static bool TryReadCargoInventoryConfig(this IBinaryReadStream stream0, out CargoInventoryConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
