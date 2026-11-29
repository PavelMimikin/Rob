using System.Collections.Generic;

namespace Game.Battle.NetStats.PacketStats;

public class FramePacketsModel
{
	public List<(NetworkStatsPacketType networkStatsPacketType, int size)> OneFramePackets { get; }
}
