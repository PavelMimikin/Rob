using System;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.MoneyWorkbench;

namespace Models.ReferencesProject.Descriptions.Plot;

public static class MoneyWorkbenchSpeedupUpgradeDescriptions
{
	private static readonly Enum<MoneyWorkbenchSpeedupUpgradeDescription> _enum;

	public static ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeDescription> Enum => null;

	public static MoneyWorkbenchSpeedupUpgradeDescription Speedup0 { get; }

	public static MoneyWorkbenchSpeedupUpgradeDescription Speedup1 { get; }

	public static MoneyWorkbenchSpeedupUpgradeDescription Speedup2 { get; }

	private static MoneyWorkbenchSpeedupUpgradeDescription New(string id, float dirtyCashPerPeriodModifier, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
