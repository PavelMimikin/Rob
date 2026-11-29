using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Ecs.Message;
using Framework.Ecs.MessageEncoder;
using Framework.Network.Client.NetworkPeer;
using Framework.Value.Values;
using GameStates;

namespace Network.Connection;

public class RoomConnection : IPeerConnection, IRoomConnection
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendMessage_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncBuilder<IEither<IValue, IValue>> _003C_003Et__builder;

		public RoomConnection _003C_003E4__this;

		public IMessage message;

		private object _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static readonly IValue _error;

	private readonly INetworkPeer _peer;

	private readonly RoomConnectionInfo _connectionInfo;

	private readonly ConnectionState _connectionState;

	private readonly IMessageEncoder _messageEncoder;

	private readonly Queue<(byte[] bytes, long ts)> _receivedRequests;

	private Awaiter<Unit> _disconnectDeferred;

	public int RoundTripTime => 0;

	public float PacketLoss => 0f;

	public int Mtu => 0;

	public int PacketsSent => 0;

	public int PacketsLost => 0;

	public int IncomingDataTotal => 0;

	public int OutgoingDataTotal => 0;

	public RoomConnection(INetworkPeer peer, RoomConnectionInfo connectionInfo, ConnectionState connectionState, IMessageEncoder messageEncoder)
	{
	}

	[AsyncStateMachine(typeof(_003CSendMessage_003Ed__8))]
	public IAwaiter<IEither<IValue, IValue>> SendMessage(IMessage message)
	{
		return null;
	}

	public void UnreliableSendMessage(IMessage message)
	{
	}

	public bool TryGetReceivedRequest(out (byte[] bytes, long ts) result)
	{
		result = default;
		return false;
	}

	public void Update()
	{
	}

	private void ProcessPackets()
	{
	}

	private void HandleLeftResponse(IMessage message, IEither<IValue, IValue> response)
	{
	}

	private bool TryParseLeftResponse(IValue response, out string stringResponse)
	{
		stringResponse = null;
		return false;
	}

	IAwaiter<IEither<int, Unit>> IPeerConnection.Connect(IPAddress address, int port, int rtt)
	{
		return null;
	}

	IAwaiter<IEither<IValue, IValue>> IPeerConnection.Authorize(string destination, string peer, string token)
	{
		return null;
	}

	public IAwaiter<Unit> Disconnect()
	{
		return null;
	}
}
