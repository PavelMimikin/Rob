using Models.Replication.BattleEntityDescription;

namespace Models.Replication.ReplicatedBattleEntitiesCollection
{
	public interface IReplicatedBattleEntitiesCollection
	{
		BattleEntityReplicationDescription Description { get; }

		int Count { get; }

		void Add(int entityId);

		int Get(int index);

		void Clear();
	}
}
