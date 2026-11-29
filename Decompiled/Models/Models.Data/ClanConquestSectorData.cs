using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data;

public class ClanConquestSectorData : CompositeData
{
	public IPrimitiveData<string> ClanId { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<string> ClanName { get; }

	public IPrimitiveData<ClanEmblemDescription> Emblem { get; }

	public IPrimitiveData<int> ClanBattleStartOffsetIndex { get; }

	public IPrimitiveData<bool> IsAuctionStarted { get; }

	public IPrimitiveData<int> PeriodIndex { get; }
}
