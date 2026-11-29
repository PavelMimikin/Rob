using System;
using System.Collections.Generic;
using Models.References.Realm;
using References.Attributes;

namespace Models.References.VendorTree;

[BinarySerializable]
public class VendorTreeNodeParams
{
	public bool IsEnabled { get; }

	public InventoryItemsPrice ItemsPrice { get; }

	public int CoinsPrice { get; }

	public int RequiredImprisonmentYears { get; }

	public Func<TierDescription> RequiredTierFunc { get; }

	public TierDescription RequiredTier => null;

	public Lazy<IReadOnlyList<VendorTreeNodeDescription>> RequiredNodesLazy { get; }

	public IReadOnlyList<VendorTreeNodeDescription> RequiredNodes => null;

	public VendorTreeNodeParams(bool isEnabled, InventoryItemsPrice itemsPrice, int coinsPrice, int requiredImprisonmentYears, Func<TierDescription> requiredTierFunc, Lazy<IReadOnlyList<VendorTreeNodeDescription>> requiredNodesLazy)
	{
	}
}
