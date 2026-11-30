using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.ENetCS.Managed;

namespace Framework.Network.Client.TransportPeer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IBackgroundThreadPeer
	{
		void ReceiveConnected(long ts, Peer peer);

		void ReceiveDisconnected(long ts, int reason);

		void ReceiveMessage(long ts, byte channel, IMemoryOwner<byte> payload);

		void UpdateQuality();

		void UpdateStatistic(long ts);
	}
}
