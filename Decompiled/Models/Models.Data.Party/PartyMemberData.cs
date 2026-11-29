using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Location;
using Models.References.Party;
using Models.References.Realm;

namespace Models.Data.Party;

public class PartyMemberData : CompositeData
{
	public IPrimitiveData<long> PublicId { get; }

	public IPrimitiveData<string> Nickname { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<bool> IsLeader { get; }

	public IPrimitiveData<PartyReadyCheckStatusDescription> ReadyCheckStatus { get; }

	public IPrimitiveData<BattleModeDescription> BattleMode { get; }

	public IPrimitiveData<LocationDescription> Location { get; }

	public IPrimitiveData<SectorDescription> Sector { get; }

	public IPrimitiveData<SettlementDescription> Settlement { get; }

	public IPrimitiveData<bool> IsParticipatingInPartyEnter { get; }

	public IPrimitiveData<SectorDescription> PlotSector { get; }

	public IPrimitiveData<SettlementDescription> PlotSettlement { get; }
}
