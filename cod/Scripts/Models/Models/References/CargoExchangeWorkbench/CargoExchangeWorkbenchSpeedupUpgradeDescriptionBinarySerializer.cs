using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoExchangeWorkbench
{
	public static class CargoExchangeWorkbenchSpeedupUpgradeDescriptionBinarySerializer
	{
		public static void WriteCargoExchangeWorkbenchSpeedupUpgradeDescription(this IBinaryWriteStream stream0, CargoExchangeWorkbenchSpeedupUpgradeDescription value)
		{
		}

		public static bool TryReadCargoExchangeWorkbenchSpeedupUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoExchangeWorkbenchSpeedupUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
