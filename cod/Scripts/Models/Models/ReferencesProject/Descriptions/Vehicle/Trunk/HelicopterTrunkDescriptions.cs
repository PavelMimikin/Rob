using Framework.Replication.Enum;
using Models.References.CargoInventory;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Vehicle.Trunk
{
	public static class HelicopterTrunkDescriptions
	{
		private static readonly Enum<HelicopterTrunkDescription> _enum;

		public static ReadOnlyEnum<HelicopterTrunkDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private static HelicopterTrunkDescription New(string id, InventoryCellsSizeDescription inventory, CargoInventoryDescription cargoInventory, VehicleTrunkInventorySettingsDescription inventorySettings)
		{
			return null;
		}
	}
}
