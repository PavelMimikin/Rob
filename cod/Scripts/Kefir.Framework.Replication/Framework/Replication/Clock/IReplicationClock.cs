namespace Framework.Replication.Clock
{
	public interface IReplicationClock
	{
		int Tick { get; }

		int HistoryTicks { get; }
	}
}
