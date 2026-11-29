using System;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench;

public static class CargoOpenWorkbenchSpeedupUpgradeDescriptions
{
	private static readonly Enum<CargoOpenWorkbenchSpeedupUpgradeDescription> _enum;

	public static ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeDescription> Enum => null;

	public static CargoOpenWorkbenchSpeedupUpgradeDescription Toolbox1 { get; }

	public static CargoOpenWorkbenchSpeedupUpgradeDescription CircularSaw1 { get; }

	public static CargoOpenWorkbenchSpeedupUpgradeDescription PlasmaCutter1 { get; }

	private static CargoOpenWorkbenchSpeedupUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc, CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription slotType, float speedupPercent)
	{
		return null;
	}
}
