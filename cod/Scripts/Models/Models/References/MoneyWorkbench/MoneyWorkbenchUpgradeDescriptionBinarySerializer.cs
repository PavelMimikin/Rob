using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.MoneyWorkbench
{
	public static class MoneyWorkbenchUpgradeDescriptionBinarySerializer
	{
		public static void WriteMoneyWorkbenchUpgradeDescription(this IBinaryWriteStream stream0, MoneyWorkbenchUpgradeDescription value)
		{
		}

		public static bool TryReadMoneyWorkbenchUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeDescription> MoneyWorkbenchSpeedupUpgradeDescriptionEnum, out MoneyWorkbenchUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
