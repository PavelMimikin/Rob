using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.VendorTree
{
	public static class VendorTreeNodeDescriptionBinarySerializer
	{
		public static void WriteVendorTreeNodeDescription(this IBinaryWriteStream stream0, VendorTreeNodeDescription value)
		{
		}

		public static bool TryReadVendorTreeNodeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out VendorTreeNodeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
