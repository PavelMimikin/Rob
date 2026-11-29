using System.Numerics;
using Core;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class RotationTimeline
{
	private readonly TimelineList<RotationData> _timeline;

	public long LastTs => 0L;

	public void PutLookDirection(Vector3 lookDirection, long ts)
	{
	}

	public void PutOrientation(Quaternion orientation, long ts)
	{
	}

	public RotationData Calculate(long ts, long snapshotTimeInterval)
	{
		return default;
	}

	private void GetSuitableInterval(long ts, int count, out RotationData from, out RotationData to)
	{
		from = default;
		to = default;
	}

	private static long Clamp(long ts, long min, long max)
	{
		return 0L;
	}

	public void SafeClear(long relevantTs, int itemsToKeepInCollection = 2)
	{
	}
}
