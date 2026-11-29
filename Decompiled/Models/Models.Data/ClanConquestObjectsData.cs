using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.References.ClanBattle;

namespace Models.Data;

public class ClanConquestObjectsData : CompositeData
{
	public MigrationVersionData MigrationVersion { get; }

	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> Objects { get; }
}
