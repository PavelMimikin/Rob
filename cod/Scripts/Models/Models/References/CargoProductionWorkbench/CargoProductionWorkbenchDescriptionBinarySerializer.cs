using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoProductionWorkbench
{
	public static class CargoProductionWorkbenchDescriptionBinarySerializer
	{
		public static void WriteCargoProductionWorkbenchDescription(this IBinaryWriteStream stream0, CargoProductionWorkbenchDescription value)
		{
		}

		public static bool TryReadCargoProductionWorkbenchDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoProductionWorkbenchDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotDescriptionEnum, out Lazy<IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
