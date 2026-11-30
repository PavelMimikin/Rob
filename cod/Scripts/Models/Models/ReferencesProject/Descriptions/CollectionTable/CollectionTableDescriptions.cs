using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CollectionTable
{
	public static class CollectionTableDescriptions
	{
		private static readonly Enum<CollectionTableDescription> _enum;

		[CompilerGenerated]
		private static readonly CollectionTableDescription _003CCollectionTable2_003Ek__BackingField;

		public static ReadOnlyEnum<CollectionTableDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CollectionTableDescription CollectionTable2
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTable2_003Ek__BackingField;
			}
		}

		private static CollectionTableContext CreateCollectionTable2Context()
		{
			return null;
		}

		private static CollectionTableDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, CollectionTableContext context)
		{
			return null;
		}
	}
}
