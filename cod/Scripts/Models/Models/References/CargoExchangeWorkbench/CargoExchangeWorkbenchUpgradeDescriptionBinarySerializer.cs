using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.CargoExchangeWorkbench
{
	public static class CargoExchangeWorkbenchUpgradeDescriptionBinarySerializer
	{
		public static void WriteCargoExchangeWorkbenchUpgradeDescription(this IBinaryWriteStream stream0, CargoExchangeWorkbenchUpgradeDescription value)
		{
		}

		public static bool TryReadCargoExchangeWorkbenchUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> CargoExchangeWorkbenchAdditionalSlotUpgradeDescriptionEnum, ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeDescription> CargoExchangeWorkbenchSpeedupUpgradeDescriptionEnum, out CargoExchangeWorkbenchUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
