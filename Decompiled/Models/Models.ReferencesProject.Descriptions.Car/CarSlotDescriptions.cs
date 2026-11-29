using System;
using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarSlotDescriptions
{
	private static readonly Enum<CarSlotDescription> _enum;

	public static ReadOnlyEnum<CarSlotDescription> Enum => null;

	public static CarSlotDescription FukurouSpark { get; }

	public static CarSlotDescription FukurouTensa { get; }

	public static CarSlotDescription LonghornVan { get; }

	public static CarSlotDescription RoyalE { get; }

	public static CarSlotDescription LonghornTitan { get; }

	public static CarSlotDescription RoyalJ { get; }

	public static CarSlotDescription LonghornWild { get; }

	public static CarSlotDescription BulettiSoltempra { get; }

	public static CarSlotDescription PoliceCar { get; }

	private static CarSlotDescription New(string id, Func<CarDescription> defaultCarFunc, Func<InventoryItemDescription> inventoryItemFunc, CarTrunkDescription trunk, bool hasUpgradeSlots)
	{
		return null;
	}
}
