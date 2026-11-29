using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class SuspensionCarUpgradeDescriptions
{
	private static readonly Enum<SuspensionCarUpgradeDescription> _enum;

	public static ReadOnlyEnum<SuspensionCarUpgradeDescription> Enum => null;

	public static SuspensionCarUpgradeDescription Suspension1 { get; }

	public static SuspensionCarUpgradeDescription Suspension2 { get; }

	private static SuspensionCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
