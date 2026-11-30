using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Cop
{
	public static class PoliceBadgeDescriptionBinarySerializer
	{
		public static void WritePoliceBadgeDescription(this IBinaryWriteStream stream0, PoliceBadgeDescription value)
		{
		}

		public static bool TryReadPoliceBadgeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out PoliceBadgeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
