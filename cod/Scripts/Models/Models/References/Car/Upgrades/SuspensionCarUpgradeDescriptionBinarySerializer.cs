using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class SuspensionCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteSuspensionCarUpgradeDescription(this IBinaryWriteStream stream0, SuspensionCarUpgradeDescription value)
		{
		}

		public static bool TryReadSuspensionCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out SuspensionCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
