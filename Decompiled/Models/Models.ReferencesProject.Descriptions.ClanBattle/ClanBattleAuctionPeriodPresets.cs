using Models.References.ClanBattle;

namespace Models.ReferencesProject.Descriptions.ClanBattle;

public static class ClanBattleAuctionPeriodPresets
{
	public static ClanBattleAuctionPeriodConfig DevelopSectors { get; }

	public static ClanBattleAuctionPeriodConfig DevelopObjects { get; }

	public static ClanBattleAuctionPeriodConfig PerformanceSectors { get; }

	public static ClanBattleAuctionPeriodConfig PerformanceObjects { get; }

	public static ClanBattleAuctionPeriodConfig NightSectors { get; }

	public static ClanBattleAuctionPeriodConfig NightObjects { get; }

	public static ClanBattleAuctionPeriodConfig PlaytestSectors { get; }

	public static ClanBattleAuctionPeriodConfig PlaytestObjects { get; }

	public static ClanBattleAuctionPeriodConfig ProductionSectors { get; }

	public static ClanBattleAuctionPeriodConfig ProductionObjects { get; }

	private static ClanBattleAuctionPeriodConfig New(long period, long periodStartTs, long betsPhaseDuration, long clanBattleStartTsSincePeriodStart, long clanBattleStartOffsetTime, int clanBattleStartOffsetsCount, int clanBattleDefaultStartOffsetIndex)
	{
		return null;
	}
}
