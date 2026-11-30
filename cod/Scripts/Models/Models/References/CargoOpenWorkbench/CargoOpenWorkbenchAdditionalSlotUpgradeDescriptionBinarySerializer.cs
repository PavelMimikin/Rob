using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoOpenWorkbench
{
	public static class CargoOpenWorkbenchAdditionalSlotUpgradeDescriptionBinarySerializer
	{
		public static void WriteCargoOpenWorkbenchAdditionalSlotUpgradeDescription(this IBinaryWriteStream stream0, CargoOpenWorkbenchAdditionalSlotUpgradeDescription value)
		{
		}

		public static bool TryReadCargoOpenWorkbenchAdditionalSlotUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoOpenWorkbenchAdditionalSlotUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
