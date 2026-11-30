using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class TurbochargerCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteTurbochargerCarUpgradeDescription(this IBinaryWriteStream stream0, TurbochargerCarUpgradeDescription value)
		{
		}

		public static bool TryReadTurbochargerCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out TurbochargerCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
