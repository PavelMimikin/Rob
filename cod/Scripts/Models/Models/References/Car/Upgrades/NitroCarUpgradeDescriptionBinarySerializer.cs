using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class NitroCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteNitroCarUpgradeDescription(this IBinaryWriteStream stream0, NitroCarUpgradeDescription value)
		{
		}

		public static bool TryReadNitroCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out NitroCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
