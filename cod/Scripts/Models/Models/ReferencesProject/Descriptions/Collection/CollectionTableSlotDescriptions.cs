using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Collection;

namespace Models.ReferencesProject.Descriptions.Collection
{
	public static class CollectionTableSlotDescriptions
	{
		public const int MaxCooldownCollectionPeriod = 2;

		private static readonly Enum<CollectionTableSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly CollectionTableSlotDescription _003CSlot0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CollectionTableSlotDescription _003CSlot1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CollectionTableSlotDescription _003CSlot2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CollectionTableSlotDescription _003CSlot3_003Ek__BackingField;

		public static ReadOnlyEnum<CollectionTableSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CollectionTableSlotDescription Slot0
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot0_003Ek__BackingField;
			}
		}

		public static CollectionTableSlotDescription Slot1
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot1_003Ek__BackingField;
			}
		}

		public static CollectionTableSlotDescription Slot2
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot2_003Ek__BackingField;
			}
		}

		public static CollectionTableSlotDescription Slot3
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot3_003Ek__BackingField;
			}
		}

		private static CollectionTableSlotDescription New(string id, IReadOnlyList<CollectionDescription> availableCollections, int cooldownCollectionPeriod, long refreshCooldownTime, CollectionTableUpgradeSlotDescription requiredUpgrade)
		{
			return null;
		}
	}
}
