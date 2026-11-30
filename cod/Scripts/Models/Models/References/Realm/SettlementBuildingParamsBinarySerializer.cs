using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Location;

namespace Models.References.Realm
{
	public static class SettlementBuildingParamsBinarySerializer
	{
		public static void WriteSettlementBuildingParams(this IBinaryWriteStream stream0, SettlementBuildingParams value)
		{
		}

		public static bool TryReadSettlementBuildingParams(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, out SettlementBuildingParams value0)
		{
			value0 = null;
			return false;
		}
	}
}
