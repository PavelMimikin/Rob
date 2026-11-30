using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Realm;

namespace Models.References.VendorTree
{
	public static class VendorTreeNodeParamsBinarySerializer
	{
		public static void WriteVendorTreeNodeParams(this IBinaryWriteStream stream0, VendorTreeNodeParams value)
		{
		}

		public static bool TryReadVendorTreeNodeParams(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out VendorTreeNodeParams value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out Lazy<IReadOnlyList<VendorTreeNodeDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
