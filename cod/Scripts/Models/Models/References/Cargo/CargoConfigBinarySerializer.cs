using Framework.Core.BinaryStream;

namespace Models.References.Cargo
{
	public static class CargoConfigBinarySerializer
	{
		public static void WriteCargoConfig(this IBinaryWriteStream stream0, CargoConfig value)
		{
		}

		public static bool TryReadCargoConfig(this IBinaryReadStream stream0, out CargoConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
