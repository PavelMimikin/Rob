using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Vehicle.Trunk
{
	public static class CarTrunkDescriptionBinarySerializer
	{
		public static void WriteCarTrunkDescription(this IBinaryWriteStream stream0, CarTrunkDescription value)
		{
		}

		public static bool TryReadCarTrunkDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> VehicleTrunkInventorySettingsDescriptionEnum, out CarTrunkDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
