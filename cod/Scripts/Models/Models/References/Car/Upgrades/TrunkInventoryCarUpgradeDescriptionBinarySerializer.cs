using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class TrunkInventoryCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteTrunkInventoryCarUpgradeDescription(this IBinaryWriteStream stream0, TrunkInventoryCarUpgradeDescription value)
		{
		}

		public static bool TryReadTrunkInventoryCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out TrunkInventoryCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
