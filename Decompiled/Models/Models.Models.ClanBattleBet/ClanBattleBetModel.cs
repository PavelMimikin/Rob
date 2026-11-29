using Models.Data.Clan;
using Models.References.Clan;

namespace Models.Models.ClanBattleBet;

public class ClanBattleBetModel<T>
{
	private readonly ClanBattleBetData _data;

	public T Description { get; }

	public bool IsActive => false;

	public int PeriodIndex => 0;

	public string ClanId => null;

	public string ClanName => null;

	public string ClanTag => null;

	public ClanEmblemDescription Emblem => null;

	public int StartOffsetIndex => 0;

	public int Amount => 0;

	public ClanBattleBetModel(T description, ClanBattleBetData data)
	{
	}

	public void Set(int periodIndex, string clanId, string clanName, string clanTag, ClanEmblemDescription emblem, int startOffsetIndex, int amount)
	{
	}

	public void Unset()
	{
	}

	private void Set(bool isActive, int periodIndex, string clanId, string clanName, string clanTag, ClanEmblemDescription emblem, int startOffsetIndex, int amount)
	{
	}
}
