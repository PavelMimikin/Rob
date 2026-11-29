namespace Framework.Replication.Clock;

public class ReplicationClock : IReplicationClockControl, IReplicationClock
{
	private const int _noTick = 0;

	private readonly int _historyTicks;

	private int _tick;

	public int Tick => 0;

	public int HistoryTicks => 0;

	public ReplicationClock(int historyTicks)
	{
	}

	public void Advance()
	{
	}
}
