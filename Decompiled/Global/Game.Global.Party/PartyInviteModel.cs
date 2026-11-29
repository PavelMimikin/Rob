using Models.Data.Party;

namespace Game.Global.Party;

public class PartyInviteModel
{
	private readonly PartyInviteData _partyInviteData;

	public long PublicId => 0L;

	public string Nickname => null;

	public bool IsExist => false;

	public PartyInviteModel(PartyInviteData partyInviteData)
	{
	}
}
