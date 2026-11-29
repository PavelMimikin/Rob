using Models.Replication.BattleEntitiesDescriptions;
using Models.Replication.BattleEntityDescription;
using Models.Replication.EntityDataBuilder;
using Models.Replication.EntityStreamReader;

namespace Models.Replication.BattleEntityReadDescription;

public class BattleEntityReadDescription
{
	public BattleEntityReplicationDescription ReplicationDescription { get; }

	public IEntityStreamReader EntityStreamReader { get; }

	public IEntityDataBuilder EntityDataBuilder { get; }

	public EntityCacheType EntityCacheType { get; }

	public BattleEntityReadDescription(BattleEntityReplicationDescription replicationDescription, IEntityStreamReader entityStreamReader, IEntityDataBuilder entityDataBuilder, EntityCacheType entityCacheType)
	{
	}
}
