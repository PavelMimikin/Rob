using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.MoneyWorkbench
{
	public static class MoneyWorkbenchSpeedupUpgradeDescriptionBinarySerializer
	{
		public static void WriteMoneyWorkbenchSpeedupUpgradeDescription(this IBinaryWriteStream stream0, MoneyWorkbenchSpeedupUpgradeDescription value)
		{
		}

		public static bool TryReadMoneyWorkbenchSpeedupUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out MoneyWorkbenchSpeedupUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
