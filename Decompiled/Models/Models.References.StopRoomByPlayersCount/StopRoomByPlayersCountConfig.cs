using References.Attributes;

namespace Models.References.StopRoomByPlayersCount;

[BinarySerializable]
public class StopRoomByPlayersCountConfig
{
	public long CheckPeriod { get; }

	public long PlayersDisconnectTime { get; }

	public int MinPlayersCount { get; }

	public StopRoomByPlayersCountConfig(long checkPeriod, long playersDisconnectTime, int minPlayersCount)
	{
	}
}
