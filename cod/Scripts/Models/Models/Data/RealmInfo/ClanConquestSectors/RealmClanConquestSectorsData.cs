using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References.Realm;

namespace Models.Data.RealmInfo.ClanConquestSectors
{
	public class RealmClanConquestSectorsData : DictionaryData<SectorDescription, RealmClanConquestSectorData>
	{
		public RealmClanConquestSectorsData()
			: base(0, (IPrimitiveSerializer<SectorDescription>)null, (Func<SectorDescription, RealmClanConquestSectorData>)null)
		{
		}
	}
}
