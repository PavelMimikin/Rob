using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Location;
using Models.References.SettlementBuilding;

namespace Models.References.Realm
{
	public static class SectorWithParamsBinarySerializer
	{
		public static void WriteSectorWithParams(this IBinaryWriteStream stream0, SectorWithParams value)
		{
		}

		public static bool TryReadSectorWithParams(this IBinaryReadStream stream0, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out SectorWithParams value0)
		{
			value0 = null;
			return false;
		}
	}
}
