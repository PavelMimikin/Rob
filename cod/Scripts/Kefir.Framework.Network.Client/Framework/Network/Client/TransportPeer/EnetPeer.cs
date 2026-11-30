using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.Queue;
using Framework.ENetCS.Managed;
using Framework.Network.Client.Host;
using Framework.Network.Command;

namespace Framework.Network.Client.TransportPeer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class EnetPeer : ITransportPeer, IBackgroundThreadPeer
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		private sealed class ConnectCommand : ICommand, IDisposable, IEquatable<ConnectCommand>
		{
			private readonly EnetPeer _enetPeer;

			private readonly IPAddress _address;

			private readonly int _port;

			private readonly int _startRtt;

			[CompilerGenerated]
			private Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public ConnectCommand(EnetPeer enetPeer, IPAddress address, int port, int startRtt)
			{
			}

			public void Execute(long ts)
			{
			}

			public void Dispose()
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ConnectCommand left, ConnectCommand right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ConnectCommand left, ConnectCommand right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(ConnectCommand other)
			{
				return false;
			}

			[CompilerGenerated]
			private ConnectCommand(ConnectCommand original)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		private sealed class DisconnectNowCommand : ICommand, IDisposable, IEquatable<DisconnectNowCommand>
		{
			private readonly EnetPeer _enetPeer;

			[CompilerGenerated]
			private Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public DisconnectNowCommand(EnetPeer enetPeer)
			{
			}

			public void Execute(long ts)
			{
			}

			public void Dispose()
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(DisconnectNowCommand left, DisconnectNowCommand right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DisconnectNowCommand left, DisconnectNowCommand right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(DisconnectNowCommand other)
			{
				return false;
			}

			[CompilerGenerated]
			private DisconnectNowCommand(DisconnectNowCommand original)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		private sealed class DisconnectCommand : ICommand, IDisposable, IEquatable<DisconnectCommand>
		{
			private readonly EnetPeer _enetPeer;

			[CompilerGenerated]
			private Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public DisconnectCommand(EnetPeer enetPeer)
			{
			}

			public void Execute(long ts)
			{
			}

			public void Dispose()
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(DisconnectCommand left, DisconnectCommand right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DisconnectCommand left, DisconnectCommand right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(DisconnectCommand other)
			{
				return false;
			}

			[CompilerGenerated]
			private DisconnectCommand(DisconnectCommand original)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		private sealed class DisconnectLaterCommand : ICommand, IDisposable, IEquatable<DisconnectLaterCommand>
		{
			private readonly EnetPeer _enetPeer;

			[CompilerGenerated]
			private Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public DisconnectLaterCommand(EnetPeer enetPeer)
			{
			}

			public void Execute(long ts)
			{
			}

			public void Dispose()
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(DisconnectLaterCommand left, DisconnectLaterCommand right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DisconnectLaterCommand left, DisconnectLaterCommand right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(DisconnectLaterCommand other)
			{
				return false;
			}

			[CompilerGenerated]
			private DisconnectLaterCommand(DisconnectLaterCommand original)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		private sealed class SendCommand : ICommand, IDisposable, IEquatable<SendCommand>
		{
			private readonly EnetPeer _enetPeer;

			private readonly byte _channel;

			private readonly IMemoryOwner<byte> _payload;

			private readonly PacketFlags _flags;

			[CompilerGenerated]
			private Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public SendCommand(EnetPeer enetPeer, byte channel, IMemoryOwner<byte> payload, PacketFlags flags)
			{
			}

			public void Execute(long ts)
			{
			}

			public void Dispose()
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(SendCommand left, SendCommand right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SendCommand left, SendCommand right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(SendCommand other)
			{
				return false;
			}

			[CompilerGenerated]
			private SendCommand(SendCommand original)
			{
			}
		}

		private Peer? _peer;

		private uint _packetLoss;

		private uint _mtu;

		private uint _roundTripTime;

		private long _statisticUpdateTs;

		private readonly StatisticParameter _packetsSent;

		private readonly StatisticParameter _packetsLost;

		private readonly StatisticParameter _incomingDataTotal;

		private readonly StatisticParameter _outgoingDataTotal;

		private readonly ConcurrentQueue<TransportPeerPacket> _packets;

		private readonly IBackgroundThreadHost _host;

		private readonly IQueueWriter<ICommand> _commands;

		private readonly int _statisticUpdateTime;

		public EnetPeer(IBackgroundThreadHost host, IQueueWriter<ICommand> commands, int statisticUpdateTime)
		{
		}

		public void Connect(IPAddress address, int port, int startRtt)
		{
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

		public void Send(byte channel, IMemoryOwner<byte> payload)
		{
		}

		public void UnreliableSend(byte channel, IMemoryOwner<byte> payload)
		{
		}

		public bool TryGetPacket(out TransportPeerPacket packet)
		{
			packet = null;
			return false;
		}

		private void SendBuffer(byte channel, IMemoryOwner<byte> payload, PacketFlags flags)
		{
		}

		void IBackgroundThreadPeer.ReceiveConnected(long ts, Peer peer)
		{
		}

		void IBackgroundThreadPeer.ReceiveDisconnected(long ts, int reason)
		{
		}

		private void ReceiveDisconnected(int reason, long ts)
		{
		}

		void IBackgroundThreadPeer.ReceiveMessage(long ts, byte channel, IMemoryOwner<byte> payload)
		{
		}

		void IBackgroundThreadPeer.UpdateQuality()
		{
		}

		void IBackgroundThreadPeer.UpdateStatistic(long ts)
		{
		}

		private void EnqueueIncoming(TransportPeerPacket packet)
		{
		}

		private void EnqueueOutgoing(ICommand command)
		{
		}
	}
}
