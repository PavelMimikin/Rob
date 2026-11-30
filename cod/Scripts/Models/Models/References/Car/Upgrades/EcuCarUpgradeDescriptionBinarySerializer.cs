using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class EcuCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteEcuCarUpgradeDescription(this IBinaryWriteStream stream0, EcuCarUpgradeDescription value)
		{
		}

		public static bool TryReadEcuCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out EcuCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
