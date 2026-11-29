using System.Net.Sockets;

namespace GameStates;

public class RoomConnectionInfo
{
	public AddressFamily AddressFamily { get; set; }

	public bool IsNetworkHostStarted { get; set; }

	public bool NeedWaitStopped { get; set; }

	public int DefaultRtt { get; set; }

	public string Id { get; }

	public bool IsHostExist => false;

	public bool HasActualConnectData { private get; set; }

	public string Host { get; set; }

	public int Port { get; set; }

	public string Token { get; set; }

	public string Destination { get; set; }

	public string AuthorizedDestination { get; set; }

	public string Peer { get; set; }

	public bool IsConnected { get; set; }

	public bool IsAuthorized { get; set; }

	public bool IsProcessing { get; set; }

	public int LastDisconnectReason { get; set; }

	public RoomConnectionInfo(string id)
	{
	}
}
