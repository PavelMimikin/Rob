using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class TrunkInventoryCarUpgradeDescriptions
{
	private static readonly Enum<TrunkInventoryCarUpgradeDescription> _enum;

	public static ReadOnlyEnum<TrunkInventoryCarUpgradeDescription> Enum => null;

	public static int MaxAdditionalLines { get; private set; }

	public static TrunkInventoryCarUpgradeDescription Inventory1 { get; }

	public static TrunkInventoryCarUpgradeDescription Inventory2 { get; }

	public static TrunkInventoryCarUpgradeDescription Inventory3 { get; }

	private static TrunkInventoryCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc, int additionalLines)
	{
		return null;
	}
}
