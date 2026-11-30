using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Now;
using Framework.Core.Unit;
using Framework.Network.Client.NetworkProtocol;
using Framework.Network.Client.TransportPeer;
using Framework.Value.Format;
using Framework.Value.Values;

namespace Framework.Network.Client.NetworkPeer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class NetworkPeer : INetworkPeer
	{
		private readonly IValue _timeoutMessage;

		private readonly IValue _disconnectMessage;

		private const byte _reliableChannel = 0;

		private const byte _unreliableChannel = 1;

		private int _count;

		[TupleElementNames(new string[] { "TimeoutAt", "Deferred", "Id" })]
		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 1, 0, 1, 1, 1, 1 })]
		private readonly Dictionary<int, LinkedListNode<ValueTuple<long, IDeferred<IEither<IValue, IValue>>, int>>> _requests;

		[TupleElementNames(new string[] { "TimeoutAt", "Deferred", "Id" })]
		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1, 1, 1 })]
		private readonly LinkedList<ValueTuple<long, IDeferred<IEither<IValue, IValue>>, int>> _sent;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private IDeferred<IEither<int, Unit>> _connectDeferred;

		private readonly ITransportPeer _peer;

		private readonly INetworkProtocol _protocol;

		private readonly IFormat _format;

		private readonly INow _now;

		private readonly int _timeout;

		public int RoundTripTime { get; private set; }

		public float PacketLoss { get; private set; }

		public int Mtu { get; private set; }

		public int PacketsSent { get; private set; }

		public int PacketsLost { get; private set; }

		public int IncomingDataTotal { get; private set; }

		public int OutgoingDataTotal { get; private set; }

		public NetworkPeer(ITransportPeer peer, INetworkProtocol protocol, IFormat format, INow now, int timeout)
		{
		}

		public IAwaiter<IEither<int, Unit>> Connect(IPAddress address, int port, int startRtt)
		{
			return null;
		}

		public void DisconnectNow()
		{
		}

		public void Disconnect()
		{
		}

		public void DisconnectLater()
		{
		}

		public IAwaiter<IEither<IValue, IValue>> Authorize(string destination, string peer, string token)
		{
			return null;
		}

		public IAwaiter<IEither<IValue, IValue>> Request(IMemoryOwner<byte> payload)
		{
			return null;
		}

		private IAwaiter<IEither<IValue, IValue>> SendRequest(int id, IMemoryOwner<byte> payload)
		{
			return null;
		}

		public void UnreliableRequest(IMemoryOwner<byte> payload)
		{
		}

		public bool TryGetPacket([MaybeNullWhen(false)] out NetworkPeerPacket outPacket)
		{
			outPacket = null;
			return false;
		}

		private bool TryGetPacket(TransportPeerPacket inPacket, [MaybeNullWhen(false)] out NetworkPeerPacket outPacket)
		{
			outPacket = null;
			return false;
		}

		private void CompleteConnection(IEither<int, Unit> either)
		{
		}

		private bool TryGetReceivedPacket(IMemoryOwner<byte> packet, long ts, [MaybeNullWhen(false)] out NetworkPeerPacket networkPacket)
		{
			networkPacket = null;
			return false;
		}

		private void ReliableSend(IMemoryOwner<byte> payload)
		{
		}

		private void UnreliableSend(IMemoryOwner<byte> payload)
		{
		}

		private void ReceiveTimeouts()
		{
		}

		private void Clear()
		{
		}

		private void ReceiveAck(int id, IMemoryOwner<byte> memoryOwner)
		{
		}

		private void ReceiveFail(int id, IMemoryOwner<byte> memoryOwner)
		{
		}

		private void Fail([TupleElementNames(new string[] { "TimeoutAt", "Deferred", "Id" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1, 1, 1 })] LinkedListNode<ValueTuple<long, IDeferred<IEither<IValue, IValue>>, int>> node, [TupleElementNames(new string[] { "TimeoutAt", "Deferred", "Id" })][System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1, 1, 1 })] ValueTuple<long, IDeferred<IEither<IValue, IValue>>, int> pendingRequest, IValue message)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		private IValue Decode(ReadOnlySpan<byte> span)
		{
			return null;
		}
	}
}
