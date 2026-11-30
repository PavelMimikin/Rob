using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Location;

namespace Models.References.SettlementBuilding
{
	public static class SettlementBuildingBonusDescriptionBinarySerializer
	{
		public static void WriteSettlementBuildingBonusDescription(this IBinaryWriteStream stream0, SettlementBuildingBonusDescription value)
		{
		}

		public static bool TryReadSettlementBuildingBonusDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, out SettlementBuildingBonusDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out Lazy<HashSet<CargoDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, out Lazy<Dictionary<CargoProductionWorkbenchDescription, float>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, out Lazy<Dictionary<CargoChargeWorkbenchTypeDescription, float>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, out Lazy<Dictionary<CargoWorkbenchTypeDescription, float>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
