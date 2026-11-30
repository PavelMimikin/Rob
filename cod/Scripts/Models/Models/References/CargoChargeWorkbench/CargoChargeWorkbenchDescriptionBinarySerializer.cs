using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoChargeWorkbench
{
	public static class CargoChargeWorkbenchDescriptionBinarySerializer
	{
		public static void WriteCargoChargeWorkbenchDescription(this IBinaryWriteStream stream0, CargoChargeWorkbenchDescription value)
		{
		}

		public static bool TryReadCargoChargeWorkbenchDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> CargoChargeWorkbenchSpeedupUpgradeSlotDescriptionEnum, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoChargeWorkbenchDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> CargoChargeWorkbenchSpeedupUpgradeSlotDescriptionEnum, out Lazy<IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
