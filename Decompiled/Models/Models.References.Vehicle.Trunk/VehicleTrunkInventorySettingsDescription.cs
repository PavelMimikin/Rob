using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle.Trunk;

[BinarySerializable]
public class VehicleTrunkInventorySettingsDescription : MyEnumItem
{
	public int InventoryStartLinesCount { get; }

	public int InventoryUpgradeSlotsCount { get; }

	public int InventoryMaxLinesCount { get; }

	public int CargoInventoryStartSlotsCount { get; }

	public int CargoInventoryUpgradesSlotsCount { get; }

	public int CargoInventoryMaxSlotsCount { get; }

	public VehicleTrunkInventorySettingsDescription(string id, int index, int inventoryStartLinesCount, int inventoryUpgradeSlotsCount, int inventoryMaxLinesCount, int cargoInventoryStartSlotsCount, int cargoInventoryUpgradesSlotsCount, int cargoInventoryMaxSlotsCount)
		: base(null, 0)
	{
	}
}
