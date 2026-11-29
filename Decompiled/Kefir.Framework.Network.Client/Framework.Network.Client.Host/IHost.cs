using System.Net.Sockets;
using Framework.Network.Client.TransportPeer;

namespace Framework.Network.Client.Host;

public interface IHost
{
	ITransportPeer Create();

	bool Start(AddressFamily addressFamily);

	void Stop();

	bool TryGetPacket(out HostPacket packet);
}
