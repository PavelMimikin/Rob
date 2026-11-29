using Framework.Replication.Data.Primitive;
using Models.Data.Clan;
using Models.References.ClanBattle;

namespace Game.Global.Clan.Model;

public class ClanBattleAppointmentModel
{
	private readonly ClanBattleAppointmentData _data;

	private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig;

	private readonly ClanBattleTierDescription _clanBattleTier;

	private readonly IPrimitiveData<long> _regionTsOffset;

	public bool HasAppointment => false;

	public int PeriodIndex => 0;

	public int StartOffsetIndex => 0;

	public bool IsDefender => false;

	public string ClanId => null;

	public string ClanTag => null;

	public string ClanName => null;

	public ClanBattleAppointmentModel(ClanBattleAppointmentData data, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig, ClanBattleTierDescription clanBattleTier, IPrimitiveData<long> regionTsOffset)
	{
	}

	public long GetStartTs()
	{
		return 0L;
	}

	public long GetPreparePhaseEndTs()
	{
		return 0L;
	}

	public ClanBattlePhaseTimesConfig GetPhaseTimesConfig()
	{
		return null;
	}

	public bool IsAppointmentWithPreparePhase(long now)
	{
		return false;
	}
}
