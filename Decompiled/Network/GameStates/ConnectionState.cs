namespace GameStates;

public class ConnectionState
{
	public bool NeedReconnect { get; set; }

	public bool IsReplaced { get; set; }

	public int GameRequestAttempts { get; set; }

	public AuthorizationInfo AuthorizationInfo { get; }

	public RoomConnectionInfo UserConnectionInfo { get; }

	public RoomConnectionInfo RegionUserConnectionInfo { get; }

	public RoomConnectionInfo BattleConnectionInfo { get; }
}
