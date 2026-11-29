using Framework.Replication.Enum;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class VehicleTrunkInventorySettingsDescriptions
{
	private static readonly Enum<VehicleTrunkInventorySettingsDescription> _enum;

	public static ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> Enum => null;

	public static VehicleTrunkInventorySettingsDescription FukurouSpark { get; }

	public static VehicleTrunkInventorySettingsDescription FukurouTensa { get; }

	public static VehicleTrunkInventorySettingsDescription LonghornTitan { get; }

	public static VehicleTrunkInventorySettingsDescription LonghornWild { get; }

	public static VehicleTrunkInventorySettingsDescription LonghornVan { get; }

	public static VehicleTrunkInventorySettingsDescription RoyalE { get; }

	public static VehicleTrunkInventorySettingsDescription RoyalJ { get; }

	public static VehicleTrunkInventorySettingsDescription BulettiSoltempra { get; }

	public static VehicleTrunkInventorySettingsDescription PoliceCar { get; }

	public static VehicleTrunkInventorySettingsDescription PoliceLonghornWild { get; }

	public static VehicleTrunkInventorySettingsDescription PoliceLonghornOutrider { get; }

	private static VehicleTrunkInventorySettingsDescription New(int inventoryStartLinesCount, int inventoryUpgradeSlotsCount, int cargoInventoryStartSlotsCount, int cargoInventoryUpgradesSlotsCount)
	{
		return null;
	}
}
