using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class AlarmCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteAlarmCarUpgradeDescription(this IBinaryWriteStream stream0, AlarmCarUpgradeDescription value)
		{
		}

		public static bool TryReadAlarmCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out AlarmCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
