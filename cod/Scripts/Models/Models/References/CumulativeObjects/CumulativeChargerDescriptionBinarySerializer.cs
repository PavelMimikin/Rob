using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CumulativeObjects
{
	public static class CumulativeChargerDescriptionBinarySerializer
	{
		public static void WriteCumulativeChargerDescription(this IBinaryWriteStream stream0, CumulativeChargerDescription value)
		{
		}

		public static bool TryReadCumulativeChargerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CumulativeItemDescription> CumulativeItemDescriptionEnum, out CumulativeChargerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
