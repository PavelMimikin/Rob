using Models.Replication.BattleEntityDescription;
using Models.Replication.ReplicatedBattleEntitiesCollection;

namespace Models.Replication.ReplicatedBattleEntitiesCollections
{
	public interface IReplicatedBattleEntitiesCollections
	{
		IReplicatedBattleEntitiesCollection Get(BattleEntityReplicationDescription description);

		void Clear();
	}
}
