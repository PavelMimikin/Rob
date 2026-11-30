using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Value.Values;

namespace Framework.Network.Client.NetworkPeer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface INetworkPeer
	{
		int RoundTripTime { get; }

		float PacketLoss { get; }

		int Mtu { get; }

		int PacketsSent { get; }

		int PacketsLost { get; }

		int IncomingDataTotal { get; }

		int OutgoingDataTotal { get; }

		IAwaiter<IEither<int, Unit>> Connect(IPAddress address, int port, int startRtt);

		void DisconnectNow();

		void Disconnect();

		void DisconnectLater();

		IAwaiter<IEither<IValue, IValue>> Authorize(string destination, string peer, string token);

		IAwaiter<IEither<IValue, IValue>> Request(IMemoryOwner<byte> payload);

		void UnreliableRequest(IMemoryOwner<byte> payload);

		bool TryGetPacket([MaybeNullWhen(false)] out NetworkPeerPacket packet);
	}
}
