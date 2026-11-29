using System;
using Framework.Replication.Enum;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoExchangeWorkbench;

public static class CargoExchangeWorkbenchDescriptions
{
	private static readonly Enum<CargoExchangeWorkbenchDescription> _enum;

	public static ReadOnlyEnum<CargoExchangeWorkbenchDescription> Enum => null;

	public static CargoExchangeWorkbenchDescription Workbench1 { get; }

	private static CargoExchangeWorkbenchDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, int baseSlotsCount, int speedupUpgradeSlotsCount, int additionalSlotUpgradeSlotsCount, CargoExchangeWorkbenchContext context, CargoWorkbenchTypeDescription workbenchType)
	{
		return null;
	}

	private static CargoExchangeWorkbenchContext CreateWorkbench1Context()
	{
		return null;
	}
}
