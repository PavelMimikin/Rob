using System;
using Framework.Replication.Enum;
using Models.References.CargoExchangeWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoExchangeWorkbench;

public static class CargoExchangeWorkbenchSpeedupUpgradeDescriptions
{
	private static readonly Enum<CargoExchangeWorkbenchSpeedupUpgradeDescription> _enum;

	public static ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeDescription> Enum => null;

	public static CargoExchangeWorkbenchSpeedupUpgradeDescription Speedup1 { get; }

	public static CargoExchangeWorkbenchSpeedupUpgradeDescription Speedup2 { get; }

	private static CargoExchangeWorkbenchSpeedupUpgradeDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, float speedupPercent)
	{
		return null;
	}
}
