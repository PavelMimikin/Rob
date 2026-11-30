using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoExchangeWorkbench
{
	public static class CargoExchangeWorkbenchAdditionalSlotUpgradeDescriptionBinarySerializer
	{
		public static void WriteCargoExchangeWorkbenchAdditionalSlotUpgradeDescription(this IBinaryWriteStream stream0, CargoExchangeWorkbenchAdditionalSlotUpgradeDescription value)
		{
		}

		public static bool TryReadCargoExchangeWorkbenchAdditionalSlotUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoExchangeWorkbenchAdditionalSlotUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
