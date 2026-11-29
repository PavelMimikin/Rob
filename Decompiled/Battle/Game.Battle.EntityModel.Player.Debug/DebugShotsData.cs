using System.Collections.Generic;

namespace Game.Battle.EntityModel.Player.Debug;

public class DebugShotsData
{
	public Dictionary<long, ShotDebugInfoPair> Shots { get; }

	public SortedSet<long> Ticks { get; }

	public void Clear()
	{
	}
}
