using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class TurbochargerCarUpgradeDescriptions
{
	private static readonly Enum<TurbochargerCarUpgradeDescription> _enum;

	public static ReadOnlyEnum<TurbochargerCarUpgradeDescription> Enum => null;

	public static TurbochargerCarUpgradeDescription Turbocharger1 { get; }

	public static TurbochargerCarUpgradeDescription Turbocharger2 { get; }

	private static TurbochargerCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
