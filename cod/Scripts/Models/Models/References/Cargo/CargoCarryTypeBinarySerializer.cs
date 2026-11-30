using Framework.Core.BinaryStream;

namespace Models.References.Cargo
{
	public static class CargoCarryTypeBinarySerializer
	{
		public static void WriteCargoCarryType(this IBinaryWriteStream stream, CargoCarryType value)
		{
		}

		public static bool TryReadCargoCarryType(this IBinaryReadStream stream, out CargoCarryType value)
		{
			value = default(CargoCarryType);
			return false;
		}
	}
}
