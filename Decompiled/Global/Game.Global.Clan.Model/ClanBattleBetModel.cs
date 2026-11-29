using Models.Data.Clan;

namespace Game.Global.Clan.Model;

public class ClanBattleBetModel
{
	private readonly ClanBattleBetData _data;

	public bool IsActive => false;

	public bool HasClan => false;

	public int PeriodIndex => 0;

	public int StartOffsetIndex => 0;

	public string ClanId => null;

	public string ClanName => null;

	public string ClanTag => null;

	public int Amount => 0;

	public ClanBattleBetModel(ClanBattleBetData data)
	{
	}
}
