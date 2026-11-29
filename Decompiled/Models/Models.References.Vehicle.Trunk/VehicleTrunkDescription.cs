using System;
using Models.References.CargoInventory;
using Models.References.Inventory;
using Models.Utils.EnumItem;

namespace Models.References.Vehicle.Trunk;

public abstract class VehicleTrunkDescription : MyEnumItem
{
	public Func<InventoryCellsSizeDescription> InventoryFunc { get; }

	public InventoryCellsSizeDescription Inventory => null;

	public CargoInventoryDescription CargoInventory { get; }

	public Func<VehicleTrunkInventorySettingsDescription> InventorySettingsFunc { get; }

	public VehicleTrunkInventorySettingsDescription InventorySettings => null;

	public VehicleTrunkDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryFunc, CargoInventoryDescription cargoInventory, Func<VehicleTrunkInventorySettingsDescription> inventorySettingsFunc)
		: base(null, 0)
	{
	}
}
