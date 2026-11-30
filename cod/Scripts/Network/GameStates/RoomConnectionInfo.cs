using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace GameStates
{
	public class RoomConnectionInfo
	{
		[CompilerGenerated]
		private readonly string _003CId_003Ek__BackingField;

		public AddressFamily AddressFamily { get; set; }

		public bool IsNetworkHostStarted { get; set; }

		public bool NeedWaitStopped { get; set; }

		public int DefaultRtt { get; set; }

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public bool IsHostExist
		{
			get
			{
				return false;
			}
		}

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
}
