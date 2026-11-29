using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Clan;

public class OwnedClanConquestSectorData : CompositeData
{
	public IPrimitiveData<int> ClanBattleStartOffsetIndex { get; }

	public IPrimitiveData<int> CashReward { get; }
}
