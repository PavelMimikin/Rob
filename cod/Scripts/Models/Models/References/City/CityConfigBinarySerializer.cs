using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Realm;

namespace Models.References.City
{
	public static class CityConfigBinarySerializer
	{
		public static void WriteCityConfig(this IBinaryWriteStream stream0, CityConfig value)
		{
		}

		public static bool TryReadCityConfig(this IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out CityConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
