using System;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Ecs.Message;
using Framework.Value.Values;

namespace Network.Connection
{
	public interface IRoomConnection
	{
		int RoundTripTime { get; }

		float PacketLoss { get; }

		int Mtu { get; }

		int PacketsSent { get; }

		int PacketsLost { get; }

		int IncomingDataTotal { get; }

		int OutgoingDataTotal { get; }

		IAwaiter<IEither<IValue, IValue>> SendMessage(IMessage message);

		void UnreliableSendMessage(IMessage message);

		bool TryGetReceivedRequest([TupleElementNames(new string[] { "bytes", "ts" })] out ValueTuple<byte[], long> result);

		void Update();

		IAwaiter<Unit> Disconnect();
	}
}
