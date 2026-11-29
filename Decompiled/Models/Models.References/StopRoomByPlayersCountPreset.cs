namespace Models.References;

public class StopRoomByPlayersCountPreset
{
	public static readonly StopRoomByPlayersCountPreset Default;

	public static readonly StopRoomByPlayersCountPreset Disabled;

	public long CheckPeriod { get; }

	public long PlayersDisconnectTime { get; }

	public int MinPlayersCount { get; }

	private StopRoomByPlayersCountPreset(long checkPeriod, long playersDisconnectTime, int minPlayersCount)
	{
	}
}
