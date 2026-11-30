using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Collection
{
	[BinarySerializable]
	public class CollectionTableSlotDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CRefreshCooldownTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCooldownCollectionPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CollectionDescription>> _003CAvailableCollectionsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CollectionTableUpgradeSlotDescription> _003CRequiredUpgradeFunc_003Ek__BackingField;

		public IReadOnlyList<CollectionDescription> AvailableCollections
		{
			get
			{
				return null;
			}
		}

		public CollectionTableUpgradeSlotDescription RequiredUpgrade
		{
			get
			{
				return null;
			}
		}

		public long RefreshCooldownTime
		{
			[CompilerGenerated]
			get
			{
				return _003CRefreshCooldownTime_003Ek__BackingField;
			}
		}

		public int CooldownCollectionPeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldownCollectionPeriod_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<CollectionDescription>> AvailableCollectionsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableCollectionsLazy_003Ek__BackingField;
			}
		}

		public Func<CollectionTableUpgradeSlotDescription> RequiredUpgradeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredUpgradeFunc_003Ek__BackingField;
			}
		}

		public CollectionTableSlotDescription(string id, int index, Lazy<IReadOnlyList<CollectionDescription>> availableCollectionsLazy, int cooldownCollectionPeriod, long refreshCooldownTime, Func<CollectionTableUpgradeSlotDescription> requiredUpgradeFunc)
			: base(null, 0)
		{
		}
	}
}
