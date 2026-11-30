using Framework.Replication.Data.Primitive;
using Models.Data.Clan;
using Models.References.ClanBattle;

namespace Game.Global.Clan.Model
{
	public class ClanBattleAppointmentModel
	{
		private readonly ClanBattleAppointmentData _data;

		private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig;

		private readonly ClanBattleTierDescription _clanBattleTier;

		private readonly IPrimitiveData<long> _regionTsOffset;

		public bool HasAppointment
		{
			get
			{
				return false;
			}
		}

		public int PeriodIndex
		{
			get
			{
				return 0;
			}
		}

		public int StartOffsetIndex
		{
			get
			{
				return 0;
			}
		}

		public bool IsDefender
		{
			get
			{
				return false;
			}
		}

		public string ClanId
		{
			get
			{
				return null;
			}
		}

		public string ClanTag
		{
			get
			{
				return null;
			}
		}

		public string ClanName
		{
			get
			{
				return null;
			}
		}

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
}
