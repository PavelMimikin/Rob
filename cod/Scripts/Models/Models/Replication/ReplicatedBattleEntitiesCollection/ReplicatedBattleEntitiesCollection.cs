using System.Runtime.CompilerServices;
using Models.Replication.BattleEntityDescription;

namespace Models.Replication.ReplicatedBattleEntitiesCollection
{
	public class ReplicatedBattleEntitiesCollection : IReplicatedBattleEntitiesCollection
	{
		private readonly int[] _entities;

		private int _count;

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

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ReplicatedBattleEntitiesCollection(BattleEntityReplicationDescription description)
		{
		}

		public void Add(int entityId)
		{
		}

		public int Get(int index)
		{
			return 0;
		}

		public void Clear()
		{
		}
	}
}
