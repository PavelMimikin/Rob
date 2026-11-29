using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Now;
using Framework.Core.Unit;
using Framework.Network.Client.NetworkProtocol;
using Framework.Network.Client.TransportPeer;
using Framework.Value.Format;
using Framework.Value.Values;

namespace Framework.Network.Client.NetworkPeer;

public class NetworkPeer : INetworkPeer
{
	private readonly IValue _timeoutMessage;

	private readonly IValue _disconnectMessage;

	private const byte _reliableChannel = 0;

	private const byte _unreliableChannel = 1;

	private int _count;

	private readonly Dictionary<int, LinkedListNode<(long TimeoutAt, IDeferred<IEither<IValue, IValue>> Deferred, int Id)>> _requests;

	private readonly LinkedList<(long TimeoutAt, IDeferred<IEither<IValue, IValue>> Deferred, int Id)> _sent;

	private IDeferred<IEither<int, Unit>>? _connectDeferred;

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

	private void Fail(LinkedListNode<(long TimeoutAt, IDeferred<IEither<IValue, IValue>> Deferred, int Id)> node, (long TimeoutAt, IDeferred<IEither<IValue, IValue>> Deferred, int Id) pendingRequest, IValue message)
	{
	}

	private IValue Decode(ReadOnlySpan<byte> span)
	{
		return null;
	}
}
