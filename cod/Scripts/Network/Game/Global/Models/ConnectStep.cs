namespace Game.Global.Models
{
	public enum ConnectStep
	{
		Config = 0,
		References = 1,
		Game = 2,
		Dns = 3,
		Ping = 4,
		Connect = 5,
		Auth = 6,
		StartHost = 7,
		Proxy = 8
	}
}
