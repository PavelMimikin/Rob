using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Collection;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Collection
{
	public static class CollectionTableUpgradeSlotDescriptions
	{
		private static readonly Enum<CollectionTableUpgradeSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly CollectionTableUpgradeSlotDescription _003CUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CollectionTableUpgradeSlotDescription _003CRare_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CollectionTableUpgradeSlotDescription _003CLegendary_003Ek__BackingField;

		public static ReadOnlyEnum<CollectionTableUpgradeSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CollectionTableUpgradeSlotDescription Uncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CUncommon_003Ek__BackingField;
			}
		}

		public static CollectionTableUpgradeSlotDescription Rare
		{
			[CompilerGenerated]
			get
			{
				return _003CRare_003Ek__BackingField;
			}
		}

		public static CollectionTableUpgradeSlotDescription Legendary
		{
			[CompilerGenerated]
			get
			{
				return _003CLegendary_003Ek__BackingField;
			}
		}

		private static CollectionTableUpgradeSlotDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
