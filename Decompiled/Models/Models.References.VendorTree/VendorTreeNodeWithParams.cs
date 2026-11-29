using System;
using System.Collections.Generic;
using Models.References.Realm;
using References.Attributes;

namespace Models.References.VendorTree;

[BinarySerializable]
public class VendorTreeNodeWithParams
{
	public Func<VendorTreeNodeDescription> NodeFunc { get; }

	public VendorTreeNodeDescription Node => null;

	public VendorTreeNodeParams NodeParams { get; }

	public VendorTreeNodeWithParams(Func<VendorTreeNodeDescription> nodeFunc, VendorTreeNodeParams nodeParams)
	{
	}

	public static VendorTreeNodeWithParams New(VendorTreeNodeDescription node, bool isEnabled, InventoryItemsPrice itemsPrice, int coinsPrice, int requiredImprisonmentYears, TierDescription requiredTier, Func<IReadOnlyList<VendorTreeNodeDescription>> requiredNodesFunc)
	{
		return null;
	}
}
