using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.CargoSeller
{
	public static class LocationCargoSellerDescriptionBinarySerializer
	{
		public static void WriteLocationCargoSellerDescription(this IBinaryWriteStream stream0, LocationCargoSellerDescription value)
		{
		}

		public static bool TryReadLocationCargoSellerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoSellerDescription> CargoSellerDescriptionEnum, out LocationCargoSellerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
