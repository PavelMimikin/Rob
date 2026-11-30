using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CargoOpenWorkbench
{
	public static class CargoOpenWorkbenchDescriptionBinarySerializer
	{
		public static void WriteCargoOpenWorkbenchDescription(this IBinaryWriteStream stream0, CargoOpenWorkbenchDescription value)
		{
		}

		public static bool TryReadCargoOpenWorkbenchDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> CargoOpenWorkbenchAdditionalSlotUpgradeDescriptionEnum, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> CargoOpenWorkbenchSpeedupUpgradeSlotDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoOpenWorkbenchDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> CargoOpenWorkbenchAdditionalSlotUpgradeDescriptionEnum, out Lazy<IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> CargoOpenWorkbenchSpeedupUpgradeSlotDescriptionEnum, out Lazy<IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
