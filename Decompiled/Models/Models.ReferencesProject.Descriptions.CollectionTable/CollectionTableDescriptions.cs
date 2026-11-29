using System;
using Framework.Replication.Enum;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CollectionTable;

public static class CollectionTableDescriptions
{
	private static readonly Enum<CollectionTableDescription> _enum;

	public static ReadOnlyEnum<CollectionTableDescription> Enum => null;

	public static CollectionTableDescription CollectionTable2 { get; }

	private static CollectionTableContext CreateCollectionTable2Context()
	{
		return null;
	}

	private static CollectionTableDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, CollectionTableContext context)
	{
		return null;
	}
}
