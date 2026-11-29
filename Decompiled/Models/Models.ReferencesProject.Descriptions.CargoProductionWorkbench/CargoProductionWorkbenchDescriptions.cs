using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoProductionWorkbench;

public static class CargoProductionWorkbenchDescriptions
{
	private static readonly Enum<CargoProductionWorkbenchDescription> _enum;

	public static ReadOnlyEnum<CargoProductionWorkbenchDescription> Enum => null;

	public static CargoProductionWorkbenchDescription Workbench1 { get; }

	public static CargoProductionWorkbenchDescription Workbench2 { get; }

	public static CargoProductionWorkbenchDescription Workbench3 { get; }

	private static CargoProductionWorkbenchDescription New(string id, CargoProductionWorkbenchContext context, Func<InventoryItemDescription> inventoryItemFunc, long resultTickDuration, int resultTickCount, IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> availableResultWeightsUpgradeSlots)
	{
		return null;
	}

	private static CargoProductionWorkbenchContext CreateWorkbench1Context()
	{
		return null;
	}

	private static CargoProductionWorkbenchContext CreateWorkbench2Context()
	{
		return null;
	}

	private static CargoProductionWorkbenchContext CreateWorkbench3Context()
	{
		return null;
	}
}
