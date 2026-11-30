using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.References.Car
{
	public static class CarSlotDescriptionBinarySerializer
	{
		public static void WriteCarSlotDescription(this IBinaryWriteStream stream0, CarSlotDescription value)
		{
		}

		public static bool TryReadCarSlotDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CarTrunkDescription> CarTrunkDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CarSlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
