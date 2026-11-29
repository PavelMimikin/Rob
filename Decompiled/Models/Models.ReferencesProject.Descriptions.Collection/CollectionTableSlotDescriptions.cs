using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Collection;

namespace Models.ReferencesProject.Descriptions.Collection;

public static class CollectionTableSlotDescriptions
{
	public const int MaxCooldownCollectionPeriod = 2;

	private static readonly Enum<CollectionTableSlotDescription> _enum;

	public static ReadOnlyEnum<CollectionTableSlotDescription> Enum => null;

	public static CollectionTableSlotDescription Slot0 { get; }

	public static CollectionTableSlotDescription Slot1 { get; }

	public static CollectionTableSlotDescription Slot2 { get; }

	public static CollectionTableSlotDescription Slot3 { get; }

	private static CollectionTableSlotDescription New(string id, IReadOnlyList<CollectionDescription> availableCollections, int cooldownCollectionPeriod, long refreshCooldownTime, CollectionTableUpgradeSlotDescription requiredUpgrade)
	{
		return null;
	}
}
