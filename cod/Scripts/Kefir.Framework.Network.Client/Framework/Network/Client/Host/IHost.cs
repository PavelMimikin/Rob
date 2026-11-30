using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Framework.Network.Client.TransportPeer;

namespace Framework.Network.Client.Host
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IHost
	{
		ITransportPeer Create();

		bool Start(AddressFamily addressFamily);

		void Stop();

		bool TryGetPacket(out HostPacket packet);
	}
}
