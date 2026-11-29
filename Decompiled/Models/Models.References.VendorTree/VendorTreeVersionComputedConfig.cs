using System.Collections.Generic;
using Framework.Core.Collections;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.VendorTree;

public class VendorTreeVersionComputedConfig
{
	public ReadOnly.Dictionary<VendorTreeNodeDescription, VendorTreeNodeParams> NodeParams { get; }

	public ReadOnly.Dictionary<InventoryItemDescription, VendorTreeNodeDescription> NodesByItem { get; }

	public ReadOnly.HashSet<InventoryItemDescription> AlwaysCountedPriceItems { get; }

	public ReadOnly.List<VendorTreeNodeDescription> NodesWithNotAlwaysCountedPriceItems { get; }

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
