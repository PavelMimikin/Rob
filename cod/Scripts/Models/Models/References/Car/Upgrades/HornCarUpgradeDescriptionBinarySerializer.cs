using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class HornCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteHornCarUpgradeDescription(this IBinaryWriteStream stream0, HornCarUpgradeDescription value)
		{
		}

		public static bool TryReadHornCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out HornCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
