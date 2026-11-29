using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Clan;
using Models.References.ClanBattle;

namespace Models.Data;

public class ClanBattleTeamData : CompositeData
{
	public IPrimitiveData<string> ClanId { get; }

	public IPrimitiveData<string> ClanName { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<ClanEmblemDescription> ClanEmblem { get; }

	public ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleMemberData> ClanMembersData { get; }
}
