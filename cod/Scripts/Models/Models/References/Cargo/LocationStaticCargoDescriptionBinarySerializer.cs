using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Cargo
{
	public static class LocationStaticCargoDescriptionBinarySerializer
	{
		public static void WriteLocationStaticCargoDescription(this IBinaryWriteStream stream0, LocationStaticCargoDescription value)
		{
		}

		public static bool TryReadLocationStaticCargoDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out LocationStaticCargoDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
