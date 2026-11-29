using System.Buffers;
using Framework.ENetCS.Managed;

namespace Framework.Network.Client.TransportPeer;

public interface IBackgroundThreadPeer
{
	void ReceiveConnected(long ts, Peer peer);

	void ReceiveDisconnected(long ts, int reason);

	void ReceiveMessage(long ts, byte channel, IMemoryOwner<byte> payload);

	void UpdateQuality();

	void UpdateStatistic(long ts);
}
