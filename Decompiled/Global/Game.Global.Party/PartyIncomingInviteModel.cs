using Models.Data.Party;

namespace Game.Global.Party;

public class PartyIncomingInviteModel
{
	private readonly UserPartyInviteData _userPartyInviteData;

	public long PublicId => 0L;

	public string Nickname => null;

	public string PartyId => null;

	public long EndTs => 0L;

	public string ClanTag => null;

	public bool IsExist => false;

	public PartyIncomingInviteModel(UserPartyInviteData userPartyInviteData)
	{
	}
}
