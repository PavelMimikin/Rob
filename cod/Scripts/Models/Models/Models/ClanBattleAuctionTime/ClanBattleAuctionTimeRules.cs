using Models.References.ClanBattle;

namespace Models.Models.ClanBattleAuctionTime
{
	public static class ClanBattleAuctionTimeRules
	{
		public static int GetPeriodIndex(long now, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset)
		{
			return 0;
		}

		public static long GetBetsPhaseEndTs(int periodIndex, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset)
		{
			return 0L;
		}

		public static long GetPeriodStartTs(int periodIndex, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset)
		{
			return 0L;
		}

		public static long GetClanBattleStartTsSincePeriodStart(int startOffsetIndex, ClanBattleAuctionPeriodConfig periodConfig)
		{
			return 0L;
		}

		public static bool IsBetsPhaseActive(long now, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset)
		{
			return false;
		}

		public static bool IsBetsPhaseActive(long now, int periodIndex, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset)
		{
			return false;
		}

		public static long GetClanBattleStartTs(int periodIndex, int startOffsetIndex, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset)
		{
			return 0L;
		}

		public static long GetClanBattleEndTs(int periodIndex, int startOffsetIndex, ClanBattleAuctionPeriodConfig periodConfig, ClanBattlePhaseTimesConfig phaseTimesConfig, long regionTsOffset)
		{
			return 0L;
		}

		public static bool CanChangeStartOffsetIndex(long now, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset)
		{
			return false;
		}
	}
}
