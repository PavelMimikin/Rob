using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Battle.NetStats.InterpolationStats
{
	public class InterpolationStatsModel
	{
		public readonly int MaxCount;

		public readonly int MaxValue;

		[CompilerGenerated]
		private readonly LinkedList<ValueTuple<int, InterpolationState>> _003CSpareTimeHistory_003Ek__BackingField;

		public LinkedList<ValueTuple<int, InterpolationState>> SpareTimeHistory
		{
			[CompilerGenerated]
			get
			{
				return _003CSpareTimeHistory_003Ek__BackingField;
			}
		}

		public void AddSpareTime(int time)
		{
		}

		public void Clear()
		{
		}
	}
}
