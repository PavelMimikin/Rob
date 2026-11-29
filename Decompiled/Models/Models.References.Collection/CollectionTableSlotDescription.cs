using System;
using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Collection;

[BinarySerializable]
public class CollectionTableSlotDescription : MyEnumItem
{
	public IReadOnlyList<CollectionDescription> AvailableCollections => null;

	public CollectionTableUpgradeSlotDescription RequiredUpgrade => null;

	public long RefreshCooldownTime { get; }

	public int CooldownCollectionPeriod { get; }

	public Lazy<IReadOnlyList<CollectionDescription>> AvailableCollectionsLazy { get; }

	public Func<CollectionTableUpgradeSlotDescription> RequiredUpgradeFunc { get; }

	public CollectionTableSlotDescription(string id, int index, Lazy<IReadOnlyList<CollectionDescription>> availableCollectionsLazy, int cooldownCollectionPeriod, long refreshCooldownTime, Func<CollectionTableUpgradeSlotDescription> requiredUpgradeFunc)
		: base(null, 0)
	{
	}
}
