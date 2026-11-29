using System;
using Framework.Replication.Enum;
using Models.References.CargoExchangeWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoExchangeWorkbench;

public static class CargoExchangeWorkbenchAdditionalSlotUpgradeDescriptions
{
	private static readonly Enum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> _enum;

	public static ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> Enum => null;

	public static CargoExchangeWorkbenchAdditionalSlotUpgradeDescription AdditionalSlot1 { get; }

	public static CargoExchangeWorkbenchAdditionalSlotUpgradeDescription AdditionalSlot2 { get; }

	private static CargoExchangeWorkbenchAdditionalSlotUpgradeDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, int additionalSlots)
	{
		return null;
	}
}
