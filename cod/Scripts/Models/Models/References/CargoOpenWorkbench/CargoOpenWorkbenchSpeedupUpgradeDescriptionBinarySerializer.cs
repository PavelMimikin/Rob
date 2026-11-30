using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoOpenWorkbench
{
	public static class CargoOpenWorkbenchSpeedupUpgradeDescriptionBinarySerializer
	{
		public static void WriteCargoOpenWorkbenchSpeedupUpgradeDescription(this IBinaryWriteStream stream0, CargoOpenWorkbenchSpeedupUpgradeDescription value)
		{
		}

		public static bool TryReadCargoOpenWorkbenchSpeedupUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoOpenWorkbenchSpeedupUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
