using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class PoliceRadioCarUpgradeDescriptionBinarySerializer
	{
		public static void WritePoliceRadioCarUpgradeDescription(this IBinaryWriteStream stream0, PoliceRadioCarUpgradeDescription value)
		{
		}

		public static bool TryReadPoliceRadioCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out PoliceRadioCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
