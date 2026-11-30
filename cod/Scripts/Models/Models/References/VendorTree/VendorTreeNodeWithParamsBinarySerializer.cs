using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Realm;

namespace Models.References.VendorTree
{
	public static class VendorTreeNodeWithParamsBinarySerializer
	{
		public static void WriteVendorTreeNodeWithParams(this IBinaryWriteStream stream0, VendorTreeNodeWithParams value)
		{
		}

		public static bool TryReadVendorTreeNodeWithParams(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out VendorTreeNodeWithParams value0)
		{
			value0 = null;
			return false;
		}
	}
}
