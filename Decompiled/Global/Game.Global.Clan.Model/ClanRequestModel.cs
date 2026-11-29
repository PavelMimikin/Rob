using Models.Data.Clan;

namespace Game.Global.Clan.Model;

public class ClanRequestModel
{
	private ClanRequestData _data;

	public long PublicId => 0L;

	public string Name => null;

	public long ExpirationTs => 0L;

	public bool HasRequest => false;

	public ClanRequestModel(ClanRequestData data)
	{
	}

	public void Set(ClanRequestData data)
	{
	}
}
