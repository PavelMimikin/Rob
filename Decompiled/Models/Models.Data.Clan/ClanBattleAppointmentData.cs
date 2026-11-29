using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan;

public class ClanBattleAppointmentData : CompositeData
{
	public IPrimitiveData<int> PeriodIndex { get; }

	public IPrimitiveData<bool> IsDefender { get; }

	public IPrimitiveData<string> ClanId { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<string> ClanName { get; }

	public IPrimitiveData<ClanEmblemDescription> ClanEmblem { get; }

	public IPrimitiveData<int> StartOffsetIndex { get; }
}
