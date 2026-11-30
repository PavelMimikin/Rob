using System.Collections.Generic;
using Models.Replication.BattleEntitiesDescriptions;
using Models.Replication.BattleEntityDescription;
using Models.Replication.ReplicatedBattleEntitiesCollection;

namespace Models.Replication.ReplicatedBattleEntitiesCollections
{
	public class ReplicatedBattleEntitiesCollections : IReplicatedBattleEntitiesCollections
	{
		private readonly Dictionary<BattleEntityReplicationDescription, IReplicatedBattleEntitiesCollection> _dictionary;

		public ReplicatedBattleEntitiesCollections(IBattleEntitiesReplicationDescriptions descriptions)
		{
		}

		public IReplicatedBattleEntitiesCollection Get(BattleEntityReplicationDescription description)
		{
			return null;
		}

		public void Clear()
		{
		}
	}
}
