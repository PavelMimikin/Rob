using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.VendorTree
{
	public class VendorTreeVersionComputedConfig
	{
		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> _003CNodeParams_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<InventoryItemDescription, VendorTreeNodeDescription> _003CNodesByItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.HashSet<InventoryItemDescription> _003CAlwaysCountedPriceItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.List<VendorTreeNodeDescription> _003CNodesWithNotAlwaysCountedPriceItems_003Ek__BackingField;

		public ReadOnly.Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> NodeParams
		{
			[CompilerGenerated]
			get
			{
				return _003CNodeParams_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<InventoryItemDescription, VendorTreeNodeDescription> NodesByItem
		{
			[CompilerGenerated]
			get
			{
				return _003CNodesByItem_003Ek__BackingField;
			}
		}

		public ReadOnly.HashSet<InventoryItemDescription> AlwaysCountedPriceItems
		{
			[CompilerGenerated]
			get
			{
				return _003CAlwaysCountedPriceItems_003Ek__BackingField;
			}
		}

		public ReadOnly.List<VendorTreeNodeDescription> NodesWithNotAlwaysCountedPriceItems
		{
			[CompilerGenerated]
			get
			{
				return _003CNodesWithNotAlwaysCountedPriceItems_003Ek__BackingField;
			}
		}

		public VendorTreeVersionComputedConfig(ReadOnlyEnum<VendorTreeNodeDescription> nodes, Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams, float alwaysCountedPriceItemThreshold)
		{
		}

		private static ReadOnly.Dictionary<InventoryItemDescription, VendorTreeNodeDescription> BuildNodesByItem(ReadOnlyEnum<VendorTreeNodeDescription> nodes, ReadOnly.Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams)
		{
			return null;
		}

		private static bool TryGetEnabledItemsPrice(ReadOnly.Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams, VendorTreeNodeDescription node, out InventoryItemsPrice itemsPrice)
		{
			itemsPrice = null;
			return false;
		}

		private static ReadOnly.HashSet<InventoryItemDescription> BuildAlwaysCountedPriceItems(ReadOnlyEnum<VendorTreeNodeDescription> nodes, ReadOnly.Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams, float threshold)
		{
			return null;
		}

		private static ReadOnly.List<VendorTreeNodeDescription> BuildNodesWithNotAlwaysCountedPriceItems(ReadOnlyEnum<VendorTreeNodeDescription> nodes, ReadOnly.Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> nodeParams, ReadOnly.HashSet<InventoryItemDescription> alwaysCountedPriceItems)
		{
			return null;
		}
	}
}
