using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Location;
using Models.References.SettlementBuilding;

namespace Models.References.Realm
{
	public static class SectorParamsBinarySerializer
	{
		public static void WriteSectorParams(this IBinaryWriteStream stream0, SectorParams value)
		{
		}

		public static bool TryReadSectorParams(this IBinaryReadStream stream0, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out SectorParams value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, out Lazy<IReadOnlyDictionary<SettlementDescription, LocationDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, out Lazy<IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
