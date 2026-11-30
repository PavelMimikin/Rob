namespace Game.Global.Analytics
{
	public class BattleReplicationStatsModel
	{
		public int WholesReceived { get; set; }

		public int DataStalls { get; set; }

		public long DataStallsMs { get; set; }

		public long LastDataReceiveTs { get; set; }
	}
}
