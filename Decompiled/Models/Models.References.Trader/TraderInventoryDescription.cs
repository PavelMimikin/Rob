using System;
using System.Collections.Generic;
using Models.References.Battle;
using Models.References.Inventory;
using Models.References.Realm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Trader;

[BinarySerializable]
public class TraderInventoryDescription : MyEnumItem
{
	public float BuyPriceModifier { get; }

	public bool IsVendorTreeLocked { get; }

	public Lazy<IReadOnlyList<InventoryItemDescription>> ItemsWithoutTierLazy { get; }

	public IReadOnlyList<InventoryItemDescription> ItemsWithoutTier => null;

	public Lazy<IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>>> ItemsListsByTiersLazy { get; }

	public IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>> ItemsListsByTiers => null;

	public Lazy<HashSet<PlayerRoleDescription>> RequiredPlayerRolesLazy { get; }

	public HashSet<PlayerRoleDescription> RequiredPlayerRoles => null;

	public Lazy<IReadOnlyList<InventoryItemDescription>> AllItemsLazy { get; }

	public IReadOnlyList<InventoryItemDescription> AllItems => null;

	public Lazy<IReadOnlyDictionary<InventoryItemDescription, TierDescription>> ItemToTierLazy { get; }

	public IReadOnlyDictionary<InventoryItemDescription, TierDescription> ItemToTier => null;

	public bool IsCategoryTrader => false;

	public TraderInventoryDescription(string id, int index, float buyPriceModifier, bool isVendorTreeLocked, Lazy<IReadOnlyList<InventoryItemDescription>> itemsWithoutTierLazy, Lazy<IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>>> itemsListsByTiersLazy, Lazy<HashSet<PlayerRoleDescription>> requiredPlayerRolesLazy)
		: base(null, 0)
	{
	}
}
