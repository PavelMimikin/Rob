using System;
using Models.References.CargoInventory;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Vehicle.Trunk
{
	[BinarySerializable]
	public class CarTrunkDescription : VehicleTrunkDescription
	{
		public CarTrunkDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryFunc, CargoInventoryDescription cargoInventory, Func<VehicleTrunkInventorySettingsDescription> inventorySettingsFunc)
			: base(null, 0, null, null, null)
		{
		}
	}
}
