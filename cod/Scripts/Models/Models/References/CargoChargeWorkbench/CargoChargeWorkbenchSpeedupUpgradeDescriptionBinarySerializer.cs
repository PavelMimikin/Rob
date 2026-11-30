using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoChargeWorkbench
{
	public static class CargoChargeWorkbenchSpeedupUpgradeDescriptionBinarySerializer
	{
		public static void WriteCargoChargeWorkbenchSpeedupUpgradeDescription(this IBinaryWriteStream stream0, CargoChargeWorkbenchSpeedupUpgradeDescription value)
		{
		}

		public static bool TryReadCargoChargeWorkbenchSpeedupUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoChargeWorkbenchSpeedupUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
