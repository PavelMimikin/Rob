using System.Net;
using Framework.ENetCS.Managed;
using Framework.Network.Client.TransportPeer;

namespace Framework.Network.Client.Host;

public interface IBackgroundThreadHost
{
	void Connect(IBackgroundThreadPeer peer, IPAddress address, int port, int startRtt, long ts);

	void DisconnectNow(IBackgroundThreadPeer peer, Peer enetPeer, int reason, long ts);
}
