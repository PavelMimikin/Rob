using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.RobberAuthority;

namespace Models.References.Inventory
{
	public static class CumulativeItemDescriptionBinarySerializer
	{
		public static void WriteCumulativeItemDescription(this IBinaryWriteStream stream0, CumulativeItemDescription value)
		{
		}

		public static bool TryReadCumulativeItemDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevelDescriptionEnum, out CumulativeItemDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
