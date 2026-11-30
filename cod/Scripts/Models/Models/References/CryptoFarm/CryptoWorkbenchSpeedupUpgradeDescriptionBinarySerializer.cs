using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CryptoFarm
{
	public static class CryptoWorkbenchSpeedupUpgradeDescriptionBinarySerializer
	{
		public static void WriteCryptoWorkbenchSpeedupUpgradeDescription(this IBinaryWriteStream stream0, CryptoWorkbenchSpeedupUpgradeDescription value)
		{
		}

		public static bool TryReadCryptoWorkbenchSpeedupUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CryptoWorkbenchSpeedupUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
