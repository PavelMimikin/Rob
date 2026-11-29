using Models.Replication.BattleEntityDescription;

namespace Models.Replication.ReplicatedBattleEntitiesCollection;

public class ReplicatedBattleEntitiesCollection : IReplicatedBattleEntitiesCollection
{
	private readonly int[] _entities;

	private int _count;

	public BattleEntityReplicationDescription Description { get; }

	public int Count => 0;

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
