using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Location;
using Models.References.SettlementBuilding;

namespace Models.References.Realm
{
	public static class SettlementBuildingWithParamsBinarySerializer
	{
		public static void WriteSettlementBuildingWithParams(this IBinaryWriteStream stream0, SettlementBuildingWithParams value)
		{
		}

		public static bool TryReadSettlementBuildingWithParams(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, out SettlementBuildingWithParams value0)
		{
			value0 = null;
			return false;
		}
	}
}
