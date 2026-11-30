using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Cargo
{
	public static class LocationCargoExchangerDescriptionBinarySerializer
	{
		public static void WriteLocationCargoExchangerDescription(this IBinaryWriteStream stream0, LocationCargoExchangerDescription value)
		{
		}

		public static bool TryReadLocationCargoExchangerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoExchangerDescription> CargoExchangerDescriptionEnum, out LocationCargoExchangerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
