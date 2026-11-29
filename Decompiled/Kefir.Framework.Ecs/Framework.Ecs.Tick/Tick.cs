namespace Framework.Ecs.Tick;

public class Tick : ITick
{
	private long _elapsedTime;

	private long _ts;

	private long _tickIndex;

	public long Ts => 0L;

	public long TickIndex => 0L;

	public long ElapsedTime => 0L;

	public long Period { get; }

	public Tick(long ts, long tickIndex, long period)
	{
	}

	public void Inc()
	{
	}
}
