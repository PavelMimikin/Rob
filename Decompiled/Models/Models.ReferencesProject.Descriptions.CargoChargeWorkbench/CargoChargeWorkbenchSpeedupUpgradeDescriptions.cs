using System;
using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoChargeWorkbench;

public static class CargoChargeWorkbenchSpeedupUpgradeDescriptions
{
	private static readonly Enum<CargoChargeWorkbenchSpeedupUpgradeDescription> _enum;

	public static ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeDescription> Enum => null;

	public static CargoChargeWorkbenchSpeedupUpgradeDescription UvLamp3 { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeDescription WaterPump2 { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeDescription Fan1 { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeDescription Evaporator1 { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeDescription Refrigerant1 { get; }

	private static CargoChargeWorkbenchSpeedupUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc, CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription slotType, float speedupPercent)
	{
		return null;
	}
}
