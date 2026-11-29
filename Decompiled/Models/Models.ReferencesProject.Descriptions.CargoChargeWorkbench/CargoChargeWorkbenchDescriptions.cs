using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoChargeWorkbench;

public static class CargoChargeWorkbenchDescriptions
{
	private static readonly Enum<CargoChargeWorkbenchDescription> _enum;

	public static ReadOnlyEnum<CargoChargeWorkbenchDescription> Enum => null;

	public static CargoChargeWorkbenchDescription GardenBed { get; }

	public static CargoChargeWorkbenchDescription LabFreezer1 { get; }

	public static CargoChargeWorkbenchDescription LabFreezer2 { get; }

	public static CargoChargeWorkbenchDescription LabFreezer3 { get; }

	private static CargoChargeWorkbenchDescription New(string id, CargoChargeWorkbenchTypeDescription workbenchType, Func<InventoryItemDescription> inventoryItemFunc, int cargoInventorySlotsCount, long tickPeriod, bool canCollectChargedCargoReward, long collectChargedCargoRewardTime, CargoChargeWorkbenchContext context, IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> speedupUpgradeSlots)
	{
		return null;
	}

	private static CargoChargeWorkbenchContext CreateGardenBedContext()
	{
		return null;
	}

	private static CargoChargeWorkbenchContext CreateLabFreezer1Context()
	{
		return null;
	}

	private static CargoChargeWorkbenchContext CreateLabFreezer2Context()
	{
		return null;
	}

	private static CargoChargeWorkbenchContext CreateLabFreezer3Context()
	{
		return null;
	}
}
