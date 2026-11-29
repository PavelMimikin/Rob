using System;
using Framework.Replication.Enum;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Collection;

public static class CollectionTableUpgradeSlotDescriptions
{
	private static readonly Enum<CollectionTableUpgradeSlotDescription> _enum;

	public static ReadOnlyEnum<CollectionTableUpgradeSlotDescription> Enum => null;

	public static CollectionTableUpgradeSlotDescription Uncommon { get; }

	public static CollectionTableUpgradeSlotDescription Rare { get; }

	public static CollectionTableUpgradeSlotDescription Legendary { get; }

	private static CollectionTableUpgradeSlotDescription New(string id, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
