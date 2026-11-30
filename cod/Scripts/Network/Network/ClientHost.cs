using System.Net.Sockets;
using Core.Updater;
using Framework.Network.Client.Host;
using GameStates;
using Network.Connection;

namespace Network
{
	public class ClientHost : IUpdater
	{
		private readonly IHost _host;

		private readonly IRoomConnection _roomConnection;

		private readonly RoomConnectionInfo _connectionInfo;

		public ClientHost(IHost host, IRoomConnection roomConnection, RoomConnectionInfo connectionInfo)
		{
		}

		public bool Start(AddressFamily addressFamily)
		{
			return false;
		}

		public void Stop()
		{
		}

		public void Update()
		{
		}

		private void ProcessPacket(HostPacket packet)
		{
		}
	}
}
