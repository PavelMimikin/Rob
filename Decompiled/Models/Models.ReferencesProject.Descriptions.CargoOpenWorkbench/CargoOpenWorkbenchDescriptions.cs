using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench;

public static class CargoOpenWorkbenchDescriptions
{
	private static readonly Enum<CargoOpenWorkbenchDescription> _enum;

	public static ReadOnlyEnum<CargoOpenWorkbenchDescription> Enum => null;

	public static CargoOpenWorkbenchDescription Workbench2 { get; }

	public static CargoOpenWorkbenchDescription LabTable1 { get; }

	private static CargoOpenWorkbenchDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, int slotsCount, CargoOpenWorkbenchContext context, CargoWorkbenchTypeDescription workbenchType, IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> additionalSlotUpgrades, IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> availableSpeedupUpgradeSlots)
	{
		return null;
	}

	private static CargoOpenWorkbenchContext CreateLabTable1Context()
	{
		return null;
	}

	private static CargoOpenWorkbenchContext CreateWorkbench2Context()
	{
		return null;
	}
}
