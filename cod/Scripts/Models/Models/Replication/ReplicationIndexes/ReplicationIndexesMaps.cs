using System.Collections.Generic;
using Models.Replication.BattleEntityDescription;

namespace Models.Replication.ReplicationIndexes
{
	public class ReplicationIndexesMaps
	{
		private readonly Dictionary<BattleEntityReplicationDescription, ReplicationIndexesMap> _dictionary;

		public ReplicationIndexesMap this[BattleEntityReplicationDescription description]
		{
			get
			{
				return null;
			}
		}

		public bool TryGet(BattleEntityReplicationDescription description, out ReplicationIndexesMap replicationIndexesMap)
		{
			replicationIndexesMap = null;
			return false;
		}
	}
}
