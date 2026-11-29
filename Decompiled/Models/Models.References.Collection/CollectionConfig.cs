using System;
using References.Attributes;

namespace Models.References.Collection;

[BinarySerializable]
public class CollectionConfig
{
	public int MaxCooldownCollectionPeriod { get; }

	public int MaxItemCount { get; }

	public CollectionTableUpgradeSlotDescription LegendaryUpgradeSlot => null;

	public Func<CollectionTableUpgradeSlotDescription> LegendaryUpgradeSlotFunc { get; }

	public CollectionConfig(int maxCooldownCollectionPeriod, int maxItemCount, Func<CollectionTableUpgradeSlotDescription> legendaryUpgradeSlotFunc)
	{
	}
}
