using System.Runtime.CompilerServices;
using Models.Models.DualDictionary;
using Models.Replication.BattleEntityDescription;

namespace Models.Replication.ReplicationIndexes
{
	public class ReplicationIndexesMap
	{
		private readonly DualDictionary<int, int> _entityIdToIndex;

		[CompilerGenerated]
		private readonly BattleEntityReplicationDescription _003CDescription_003Ek__BackingField;

		public BattleEntityReplicationDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public ReplicationIndexesMap(BattleEntityReplicationDescription description)
		{
		}

		public void Add(int entityId, int index)
		{
		}

		public void RemoveByEntityId(int entityId)
		{
		}

		public void RemoveByIndex(int index)
		{
		}

		public bool TryGetEntityId(int index, out int entityId)
		{
			entityId = default(int);
			return false;
		}

		public bool TryGetIndex(int entityId, out int index)
		{
			index = default(int);
			return false;
		}
	}
}
