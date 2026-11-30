using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.CargoOpenWorkbench
{
	public static class CargoOpenWorkbenchUpgradeDescriptionBinarySerializer
	{
		public static void WriteCargoOpenWorkbenchUpgradeDescription(this IBinaryWriteStream stream0, CargoOpenWorkbenchUpgradeDescription value)
		{
		}

		public static bool TryReadCargoOpenWorkbenchUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> CargoOpenWorkbenchAdditionalSlotUpgradeDescriptionEnum, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeDescription> CargoOpenWorkbenchSpeedupUpgradeDescriptionEnum, out CargoOpenWorkbenchUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
