using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class ClanBattleAuctionPeriodConfig
	{
		[CompilerGenerated]
		private readonly long _003CPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPeriodStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CBetsPhaseDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CClanBattleStartTsSincePeriodStart_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CClanBattleStartOffsetTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClanBattleStartOffsetsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClanBattleDefaultStartOffsetIndex_003Ek__BackingField;

		public long Period
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriod_003Ek__BackingField;
			}
		}

		public long PeriodStartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodStartTs_003Ek__BackingField;
			}
		}

		public long BetsPhaseDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CBetsPhaseDuration_003Ek__BackingField;
			}
		}

		public long ClanBattleStartTsSincePeriodStart
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleStartTsSincePeriodStart_003Ek__BackingField;
			}
		}

		public long ClanBattleStartOffsetTime
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleStartOffsetTime_003Ek__BackingField;
			}
		}

		public int ClanBattleStartOffsetsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleStartOffsetsCount_003Ek__BackingField;
			}
		}

		public int ClanBattleDefaultStartOffsetIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleDefaultStartOffsetIndex_003Ek__BackingField;
			}
		}

		public ClanBattleAuctionPeriodConfig(long period, long periodStartTs, long betsPhaseDuration, long clanBattleStartTsSincePeriodStart, long clanBattleStartOffsetTime, int clanBattleStartOffsetsCount, int clanBattleDefaultStartOffsetIndex)
		{
		}
	}
}
