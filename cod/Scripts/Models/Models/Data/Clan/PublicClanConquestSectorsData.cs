using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Realm;

namespace Models.Data.Clan
{
	public class PublicClanConquestSectorsData : ReferenceMapData<SectorDescription, PublicClanConquestSectorData>
	{
		public PublicClanConquestSectorsData()
			: base((IEnum<SectorDescription>)null, (Func<SectorDescription, PublicClanConquestSectorData>)null)
		{
		}

		public PublicClanConquestSectorsData(ClanConquestSectorsData data)
			: base((IEnum<SectorDescription>)null, (Func<SectorDescription, PublicClanConquestSectorData>)null)
		{
		}
	}
}
