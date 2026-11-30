using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Battle.NetStats.PacketStats
{
	public class FramePacketsModel
	{
		[TupleElementNames(new string[] { "networkStatsPacketType", "size" })]
		[CompilerGenerated]
		private readonly List<ValueTuple<NetworkStatsPacketType, int>> _003COneFramePackets_003Ek__BackingField;

		[TupleElementNames(new string[] { "networkStatsPacketType", "size" })]
		public List<ValueTuple<NetworkStatsPacketType, int>> OneFramePackets
		{
			[CompilerGenerated]
			get
			{
				return _003COneFramePackets_003Ek__BackingField;
			}
		}
	}
}
