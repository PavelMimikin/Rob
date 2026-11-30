using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Collection
{
	[BinarySerializable]
	public class CollectionConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxCooldownCollectionPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxItemCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CollectionTableUpgradeSlotDescription> _003CLegendaryUpgradeSlotFunc_003Ek__BackingField;

		public int MaxCooldownCollectionPeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCooldownCollectionPeriod_003Ek__BackingField;
			}
		}

		public int MaxItemCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxItemCount_003Ek__BackingField;
			}
		}

		public CollectionTableUpgradeSlotDescription LegendaryUpgradeSlot
		{
			get
			{
				return null;
			}
		}

		public Func<CollectionTableUpgradeSlotDescription> LegendaryUpgradeSlotFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLegendaryUpgradeSlotFunc_003Ek__BackingField;
			}
		}

		public CollectionConfig(int maxCooldownCollectionPeriod, int maxItemCount, Func<CollectionTableUpgradeSlotDescription> legendaryUpgradeSlotFunc)
		{
		}
	}
}
