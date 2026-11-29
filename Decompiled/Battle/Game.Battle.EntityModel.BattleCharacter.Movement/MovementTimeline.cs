using Core;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class MovementTimeline
{
	private readonly TimelineList<MovementData> _timeline;

	public long LastTs => 0L;

	public void Put(Vector3 position, long dt, long ts)
	{
	}

	public MovementData Calculate(long ts, out bool isExtrapolate)
	{
		isExtrapolate = default;
		return default;
	}

	private void GetSuitableInterval(long ts, int count, out MovementData from, out MovementData to)
	{
		from = default;
		to = default;
	}

	public void SafeClear(long relevantTs, int itemsToKeepInCollection = 2)
	{
	}
}
