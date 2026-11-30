using System.Net;
using System.Runtime.CompilerServices;
using Framework.ENetCS.Managed;
using Framework.Network.Client.TransportPeer;

namespace Framework.Network.Client.Host
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IBackgroundThreadHost
	{
		void Connect(IBackgroundThreadPeer peer, IPAddress address, int port, int startRtt, long ts);

		void DisconnectNow(IBackgroundThreadPeer peer, Peer enetPeer, int reason, long ts);
	}
}
