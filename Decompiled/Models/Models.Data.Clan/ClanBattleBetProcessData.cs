using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.Data.Clan;

public class ClanBattleBetProcessData : CompositeData
{
	public IPrimitiveData<bool> IsAdding { get; }

	public IPrimitiveData<ClanConquestObjectTypeDescription> Object { get; }

	public IPrimitiveData<SectorDescription> Sector { get; }

	public IPrimitiveData<int> PeriodIndex { get; }

	public IPrimitiveData<int> Amount { get; }

	public IPrimitiveData<string> MemberName { get; }

	public IPrimitiveData<long> MemberPublicId { get; }

	public IPrimitiveData<ClanRankDescription> MemberClanRank { get; }
}
