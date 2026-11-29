using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleAuctionPeriodConfig
{
	public long Period { get; }

	public long PeriodStartTs { get; }

	public long BetsPhaseDuration { get; }

	public long ClanBattleStartTsSincePeriodStart { get; }

	public long ClanBattleStartOffsetTime { get; }

	public int ClanBattleStartOffsetsCount { get; }

	public int ClanBattleDefaultStartOffsetIndex { get; }

	public ClanBattleAuctionPeriodConfig(long period, long periodStartTs, long betsPhaseDuration, long clanBattleStartTsSincePeriodStart, long clanBattleStartOffsetTime, int clanBattleStartOffsetsCount, int clanBattleDefaultStartOffsetIndex)
	{
	}
}
