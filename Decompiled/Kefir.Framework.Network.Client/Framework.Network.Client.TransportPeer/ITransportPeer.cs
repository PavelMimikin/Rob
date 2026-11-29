using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace Framework.Network.Client.TransportPeer;

public interface ITransportPeer
{
	void Connect(IPAddress address, int port, int startRtt);

	void DisconnectNow();

	void Disconnect();

	void DisconnectLater();

	void Send(byte channel, IMemoryOwner<byte> payload);

	void UnreliableSend(byte channel, IMemoryOwner<byte> payload);

	bool TryGetPacket([MaybeNullWhen(false)] out TransportPeerPacket packet);
}
