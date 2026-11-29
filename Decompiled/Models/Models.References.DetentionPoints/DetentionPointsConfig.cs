using References.Attributes;

namespace Models.References.DetentionPoints;

[BinarySerializable]
public class DetentionPointsConfig
{
	public int MaxAmount { get; }

	public long DecreaseTickDurationAfterIncreaseAmount { get; }

	public long DecreaseTickDuration { get; }

	public int DecreaseTickAmount { get; }

	public long IncreasePointsForKnockdownCooldown { get; }

	public long IncreasePointsForBlockEntitiesPeriod { get; }

	public DetentionPointsConfig(int maxAmount, long decreaseTickDurationAfterIncreaseAmount, long decreaseTickDuration, int decreaseTickAmount, long increasePointsForKnockdownCooldown, long increasePointsForBlockEntitiesPeriod)
	{
	}
}
