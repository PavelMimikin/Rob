using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan;

public class ClanBattleBetData : CompositeData
{
	public IPrimitiveData<bool> IsActive { get; }

	public IPrimitiveData<int> PeriodIndex { get; }

	public IPrimitiveData<string> ClanId { get; }

	public IPrimitiveData<string> ClanName { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<ClanEmblemDescription> Emblem { get; }

	public IPrimitiveData<int> StartOffsetIndex { get; }

	public IPrimitiveData<int> Amount { get; }
}
