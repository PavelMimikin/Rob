using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class ExpiringResourceDescription
{
	public long BeginTs { get; }

	public long PeriodDuration { get; }

	public int Count { get; }

	public long Cooldown { get; }

	public ExpiringResourceDescription(long beginTs, long periodDuration, int count, long cooldown)
	{
	}

	public int GetPeriodIndex(long ts)
	{
		return 0;
	}

	public long GetPeriodStartTs(int periodIndex)
	{
		return 0L;
	}
}
