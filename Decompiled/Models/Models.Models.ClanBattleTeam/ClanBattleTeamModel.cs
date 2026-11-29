using Models.Data;
using Models.Data.Clan;
using Models.Models.ClanBattleMembers;
using Models.References.Clan;

namespace Models.Models.ClanBattleTeam;

public class ClanBattleTeamModel
{
	private readonly ClanBattleTeamData _data;

	public string ClanId => null;

	public string ClanName => null;

	public string ClanTag => null;

	public ClanEmblemDescription ClanEmblem => null;

	public ClanBattleMembersModel ClanBattleMembersModel { get; }

	public ClanBattleTeamModel(ClanBattleTeamData data, ClanBattleTeamPositionsData clanBattleTeamPositionsData)
	{
	}

	public void Set(string clanId, string clanName, string clanTag, ClanEmblemDescription clanEmblemDescription)
	{
	}
}
