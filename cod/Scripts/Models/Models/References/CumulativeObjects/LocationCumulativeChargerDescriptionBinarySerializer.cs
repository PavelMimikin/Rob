using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.CumulativeObjects
{
	public static class LocationCumulativeChargerDescriptionBinarySerializer
	{
		public static void WriteLocationCumulativeChargerDescription(this IBinaryWriteStream stream0, LocationCumulativeChargerDescription value)
		{
		}

		public static bool TryReadLocationCumulativeChargerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CumulativeChargerDescription> CumulativeChargerDescriptionEnum, out LocationCumulativeChargerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
