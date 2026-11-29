using Models.Data.Clan;

namespace Game.Global.Clan.Model;

public class UserClanRequestModel
{
	private readonly RegionUserClanRequestData _data;

	public string ClanId => null;

	public long ExpirationTs => 0L;

	public UserClanRequestModel(RegionUserClanRequestData data)
	{
	}
}
