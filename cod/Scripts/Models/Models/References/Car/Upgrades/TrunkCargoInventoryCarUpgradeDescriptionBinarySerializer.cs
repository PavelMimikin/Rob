using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class TrunkCargoInventoryCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteTrunkCargoInventoryCarUpgradeDescription(this IBinaryWriteStream stream0, TrunkCargoInventoryCarUpgradeDescription value)
		{
		}

		public static bool TryReadTrunkCargoInventoryCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out TrunkCargoInventoryCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
