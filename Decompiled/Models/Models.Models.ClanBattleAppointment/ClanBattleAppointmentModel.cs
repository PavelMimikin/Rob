using Models.Data.Clan;
using Models.References.Clan;

namespace Models.Models.ClanBattleAppointment;

public class ClanBattleAppointmentModel<T>
{
	private readonly ClanBattleAppointmentData _data;

	public T Description { get; }

	public bool HasAppointment => false;

	public int PeriodIndex => 0;

	public bool IsDefender => false;

	public string ClanId => null;

	public string ClanName => null;

	public string ClanTag => null;

	public ClanEmblemDescription ClanEmblem => null;

	public int StartOffsetIndex => 0;

	public ClanBattleAppointmentModel(T description, ClanBattleAppointmentData data)
	{
	}

	public void Set(int periodIndex, bool isDefender, string clanId, string clanName, string clanTag, ClanEmblemDescription clanEmblem, int startOffsetIndex)
	{
	}

	public void Unset()
	{
	}
}
