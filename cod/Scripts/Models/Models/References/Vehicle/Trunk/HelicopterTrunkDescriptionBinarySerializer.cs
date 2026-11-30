using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Vehicle.Trunk
{
	public static class HelicopterTrunkDescriptionBinarySerializer
	{
		public static void WriteHelicopterTrunkDescription(this IBinaryWriteStream stream0, HelicopterTrunkDescription value)
		{
		}

		public static bool TryReadHelicopterTrunkDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> VehicleTrunkInventorySettingsDescriptionEnum, out HelicopterTrunkDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
