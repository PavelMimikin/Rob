using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CryptoFarm
{
	public static class CryptoWorkbenchEfficiencyUpgradeDescriptionBinarySerializer
	{
		public static void WriteCryptoWorkbenchEfficiencyUpgradeDescription(this IBinaryWriteStream stream0, CryptoWorkbenchEfficiencyUpgradeDescription value)
		{
		}

		public static bool TryReadCryptoWorkbenchEfficiencyUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CryptoWorkbenchEfficiencyUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
