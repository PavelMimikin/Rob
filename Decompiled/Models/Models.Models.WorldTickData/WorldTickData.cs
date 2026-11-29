using System.Collections.Generic;

namespace Models.Models.WorldTickData;

public class WorldTickData
{
	public HashSet<int> MovedEntities { get; }

	public HashSet<int> TriggeredAlarms { get; }

	public HashSet<(int Offset, long SimulatedTickIndex)> HitBoxesInterpolateTimes { get; }
}
