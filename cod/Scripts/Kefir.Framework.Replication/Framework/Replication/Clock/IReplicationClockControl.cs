namespace Framework.Replication.Clock
{
	public interface IReplicationClockControl : IReplicationClock
	{
		void Advance();
	}
}
