using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Realm;

namespace Models.Data;

public class ClanConquestSectorsData : CompositeData
{
	public MigrationVersionData MigrationVersion { get; }

	public ReferenceMapData<SectorDescription, ClanConquestSectorData> Sectors { get; }
}
