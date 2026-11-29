using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class TrunkCargoInventoryCarUpgradeDescriptions
{
	private static readonly Enum<TrunkCargoInventoryCarUpgradeDescription> _enum;

	public static ReadOnlyEnum<TrunkCargoInventoryCarUpgradeDescription> Enum => null;

	public static int MaxAdditionalSlots { get; private set; }

	public static TrunkCargoInventoryCarUpgradeDescription Cargo1 { get; }

	public static TrunkCargoInventoryCarUpgradeDescription Cargo2 { get; }

	private static TrunkCargoInventoryCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc, int additionalSlots)
	{
		return null;
	}
}
