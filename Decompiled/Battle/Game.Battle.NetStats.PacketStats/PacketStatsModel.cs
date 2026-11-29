using System.Collections.Generic;
using ClientCore.Utils.AverageValue;
using Framework.Core.Now;
using Game.Battle.NetStats.RateValue;

namespace Game.Battle.NetStats.PacketStats;

public class PacketStatsModel
{
	public readonly int MaxCount;

	public readonly int MaxValue;

	private const long _statisticsPeriod = 7000L;

	private const long StatisticPeriodMs = 60000L;

	public LinkedList<FramePacketsModel> Packets { get; }

	public int LastInitPacketSize { get; set; }

	public IAverageValue NotificationPackets { get; }

	public IAverageValue UpdateDiffPackets { get; }

	public IAverageValue UpdateWholePackets { get; }

	public Game.Battle.NetStats.RateValue.RateValue ExtrapolateCount { get; }

	public Game.Battle.NetStats.RateValue.RateValue DebugExtrapolateCount { get; }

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
