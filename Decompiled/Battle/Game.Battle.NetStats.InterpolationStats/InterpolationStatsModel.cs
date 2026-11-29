using System.Collections.Generic;

namespace Game.Battle.NetStats.InterpolationStats;

public class InterpolationStatsModel
{
	public readonly int MaxCount;

	public readonly int MaxValue;

	public LinkedList<(int, InterpolationState)> SpareTimeHistory { get; }

	public void AddSpareTime(int time)
	{
	}

	public void Clear()
	{
	}
}
