using Framework.Core.BinaryStream;

namespace Models.References.Cargo
{
	public static class CargoExchangerDescriptionBinarySerializer
	{
		public static void WriteCargoExchangerDescription(this IBinaryWriteStream stream0, CargoExchangerDescription value)
		{
		}

		public static bool TryReadCargoExchangerDescription(this IBinaryReadStream stream0, out CargoExchangerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
