using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Cargo;

namespace Models.References.CargoSeller
{
	public static class CargoSellerDescriptionBinarySerializer
	{
		public static void WriteCargoSellerDescription(this IBinaryWriteStream stream0, CargoSellerDescription value)
		{
		}

		public static bool TryReadCargoSellerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out CargoSellerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
