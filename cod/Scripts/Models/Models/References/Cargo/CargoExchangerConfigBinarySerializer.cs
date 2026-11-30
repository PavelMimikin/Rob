using Framework.Core.BinaryStream;

namespace Models.References.Cargo
{
	public static class CargoExchangerConfigBinarySerializer
	{
		public static void WriteCargoExchangerConfig(this IBinaryWriteStream stream0, CargoExchangerConfig value)
		{
		}

		public static bool TryReadCargoExchangerConfig(this IBinaryReadStream stream0, out CargoExchangerConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
