namespace Framework.Replication.Clock
{
	public class ReplicationClock : IReplicationClockControl, IReplicationClock
	{
		private const int _noTick = 0;

		private readonly int _historyTicks;

		private int _tick;

		public int Tick
		{
			get
			{
				return 0;
			}
		}

		public int HistoryTicks
		{
			get
			{
				return 0;
			}
		}

		public ReplicationClock(int historyTicks)
		{
		}

		public void Advance()
		{
		}
	}
}
