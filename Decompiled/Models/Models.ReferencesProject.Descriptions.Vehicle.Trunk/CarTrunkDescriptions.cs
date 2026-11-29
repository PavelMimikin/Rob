using Framework.Replication.Enum;
using Models.References.CargoInventory;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Vehicle.Trunk;

public static class CarTrunkDescriptions
{
	private static readonly Enum<CarTrunkDescription> _enum;

	public static ReadOnlyEnum<CarTrunkDescription> Enum => null;

	public static CarTrunkDescription FukurouSpark { get; }

	public static CarTrunkDescription FukurouTensa { get; }

	public static CarTrunkDescription LonghornTitan { get; }

	public static CarTrunkDescription LonghornWild { get; }

	public static CarTrunkDescription LonghornVan { get; }

	public static CarTrunkDescription RoyalE { get; }

	public static CarTrunkDescription RoyalJ { get; }

	public static CarTrunkDescription BulettiSoltempra { get; }

	public static CarTrunkDescription PoliceCar { get; }

	public static CarTrunkDescription PoliceLonghornWild { get; }

	public static CarTrunkDescription PoliceLonghornOutrider { get; }

	private static CarTrunkDescription New(string id, InventoryCellsSizeDescription inventory, CargoInventoryDescription cargoInventory, VehicleTrunkInventorySettingsDescription inventorySettings)
	{
		return null;
	}
}
