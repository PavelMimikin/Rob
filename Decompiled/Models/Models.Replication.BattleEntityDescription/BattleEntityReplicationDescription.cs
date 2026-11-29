using Framework.Replication.EnumItem;

namespace Models.Replication.BattleEntityDescription;

public class BattleEntityReplicationDescription : EnumItem
{
	public int MaxCount { get; }

	public BattleEntityReplicationDescription(string id, int index, int maxCount)
		: base(null, 0)
	{
	}
}
