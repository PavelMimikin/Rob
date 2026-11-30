using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Car.Upgrades
{
	public static class EngineCoolingCarUpgradeDescriptionBinarySerializer
	{
		public static void WriteEngineCoolingCarUpgradeDescription(this IBinaryWriteStream stream0, EngineCoolingCarUpgradeDescription value)
		{
		}

		public static bool TryReadEngineCoolingCarUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out EngineCoolingCarUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
