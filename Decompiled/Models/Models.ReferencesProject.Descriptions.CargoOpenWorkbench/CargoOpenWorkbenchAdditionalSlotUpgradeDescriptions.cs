using System;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench;

public static class CargoOpenWorkbenchAdditionalSlotUpgradeDescriptions
{
	private static readonly Enum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> _enum;

	public static ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> Enum => null;

	public static CargoOpenWorkbenchAdditionalSlotUpgradeDescription Clamp { get; }

	public static CargoOpenWorkbenchAdditionalSlotUpgradeDescription Weigher { get; }

	private static CargoOpenWorkbenchAdditionalSlotUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
