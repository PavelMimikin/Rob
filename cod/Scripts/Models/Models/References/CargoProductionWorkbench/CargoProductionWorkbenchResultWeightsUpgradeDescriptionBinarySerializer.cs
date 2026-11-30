using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoProductionWorkbench
{
	public static class CargoProductionWorkbenchResultWeightsUpgradeDescriptionBinarySerializer
	{
		public static void WriteCargoProductionWorkbenchResultWeightsUpgradeDescription(this IBinaryWriteStream stream0, CargoProductionWorkbenchResultWeightsUpgradeDescription value)
		{
		}

		public static bool TryReadCargoProductionWorkbenchResultWeightsUpgradeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoProductionWorkbenchResultWeightsUpgradeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
