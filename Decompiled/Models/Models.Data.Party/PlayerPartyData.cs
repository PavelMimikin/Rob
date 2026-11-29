using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Party;

public class PlayerPartyData : CompositeData
{
	public IPrimitiveData<bool> InParty { get; }

	public BattlePartyData Party { get; }

	public BattlePartyMembersData Members { get; }

	public PlayerPartyData(BattlePartyData partyData, BattlePartyMembersData membersData, bool inParty)
	{
	}
}
