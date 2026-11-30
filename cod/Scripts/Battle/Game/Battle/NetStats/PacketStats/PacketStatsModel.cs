using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClientCore.Utils.AverageValue;
using Framework.Core.Now;
using Game.Battle.NetStats.RateValue;

namespace Game.Battle.NetStats.PacketStats
{
	public class PacketStatsModel
	{
		public readonly int MaxCount;

		public readonly int MaxValue;

		private const long _statisticsPeriod = 7000L;

		private const long StatisticPeriodMs = 60000L;

		[CompilerGenerated]
		private readonly LinkedList<FramePacketsModel> _003CPackets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IAverageValue _003CNotificationPackets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IAverageValue _003CUpdateDiffPackets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IAverageValue _003CUpdateWholePackets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Game.Battle.NetStats.RateValue.RateValue _003CExtrapolateCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Game.Battle.NetStats.RateValue.RateValue _003CDebugExtrapolateCount_003Ek__BackingField;

		public LinkedList<FramePacketsModel> Packets
		{
			[CompilerGenerated]
			get
			{
				return _003CPackets_003Ek__BackingField;
			}
		}

		public int LastInitPacketSize { get; set; }

		public IAverageValue NotificationPackets
		{
			[CompilerGenerated]
			get
			{
				return _003CNotificationPackets_003Ek__BackingField;
			}
		}

		public IAverageValue UpdateDiffPackets
		{
			[CompilerGenerated]
			get
			{
				return _003CUpdateDiffPackets_003Ek__BackingField;
			}
		}

		public IAverageValue UpdateWholePackets
		{
			[CompilerGenerated]
			get
			{
				return _003CUpdateWholePackets_003Ek__BackingField;
			}
		}

		public Game.Battle.NetStats.RateValue.RateValue ExtrapolateCount
		{
			[CompilerGenerated]
			get
			{
				return _003CExtrapolateCount_003Ek__BackingField;
			}
		}

		public Game.Battle.NetStats.RateValue.RateValue DebugExtrapolateCount
		{
			[CompilerGenerated]
			get
			{
				return _003CDebugExtrapolateCount_003Ek__BackingField;
			}
		}

		public PacketStatsModel(INow now)
		{
		}

		public void SetNextFrame()
		{
		}

		public void Add(NetworkStatsPacketType networkStatsPacketType, int size)
		{
		}
	}
}
