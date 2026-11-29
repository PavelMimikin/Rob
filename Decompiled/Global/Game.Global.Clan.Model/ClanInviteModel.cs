using Models.Data.Clan;
using Models.References.Clan;

namespace Game.Global.Clan.Model;

public class ClanInviteModel
{
	private readonly RegionUserClanInviteData _data;

	public bool HasInvite => false;

	public string ClanId => null;

	public string ClanName => null;

	public string Tag => null;

	public ClanEmblemDescription Emblem => null;

	public string UserName => null;

	public long ExpirationTs => 0L;

	public ClanInviteModel(RegionUserClanInviteData data)
	{
	}
}
