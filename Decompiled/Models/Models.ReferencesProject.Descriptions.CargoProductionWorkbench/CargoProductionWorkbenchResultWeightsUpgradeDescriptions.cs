using System;
using Framework.Replication.Enum;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoProductionWorkbench;

public static class CargoProductionWorkbenchResultWeightsUpgradeDescriptions
{
	private static readonly Enum<CargoProductionWorkbenchResultWeightsUpgradeDescription> _enum;

	public static ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeDescription> Enum => null;

	public static CargoProductionWorkbenchResultWeightsUpgradeDescription Engine1 { get; }

	public static CargoProductionWorkbenchResultWeightsUpgradeDescription Thermometer1 { get; }

	public static CargoProductionWorkbenchResultWeightsUpgradeDescription Converter1 { get; }

	private static CargoProductionWorkbenchResultWeightsUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc, CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription slotType)
	{
		return null;
	}
}
