using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Network.Client.TransportPeer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class TransportPeerPacket : IEquatable<TransportPeerPacket>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class ConnectedTransportPeerPacket : TransportPeerPacket, IEquatable<ConnectedTransportPeerPacket>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long Ts { get; set; }

			public ConnectedTransportPeerPacket(long Ts)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ConnectedTransportPeerPacket left, ConnectedTransportPeerPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ConnectedTransportPeerPacket left, ConnectedTransportPeerPacket right)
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
			public sealed override bool Equals(TransportPeerPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ConnectedTransportPeerPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ConnectedTransportPeerPacket(ConnectedTransportPeerPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts)
			{
				Ts = default(long);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class DisconnectedTransportPeerPacket : TransportPeerPacket, IEquatable<DisconnectedTransportPeerPacket>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long Ts { get; set; }

			public int Reason { get; set; }

			public DisconnectedTransportPeerPacket(long Ts, int Reason)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(DisconnectedTransportPeerPacket left, DisconnectedTransportPeerPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DisconnectedTransportPeerPacket left, DisconnectedTransportPeerPacket right)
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
			public sealed override bool Equals(TransportPeerPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(DisconnectedTransportPeerPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected DisconnectedTransportPeerPacket(DisconnectedTransportPeerPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out int Reason)
			{
				Ts = default(long);
				Reason = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ReceivedTransportPeerPacket : TransportPeerPacket, IEquatable<ReceivedTransportPeerPacket>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long Ts { get; set; }

			public byte Channel { get; set; }

			public IMemoryOwner<byte> Payload { get; set; }

			public ReceivedTransportPeerPacket(long Ts, byte Channel, IMemoryOwner<byte> Payload)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ReceivedTransportPeerPacket left, ReceivedTransportPeerPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ReceivedTransportPeerPacket left, ReceivedTransportPeerPacket right)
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
			public sealed override bool Equals(TransportPeerPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ReceivedTransportPeerPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ReceivedTransportPeerPacket(ReceivedTransportPeerPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Ts, out byte Channel, out IMemoryOwner<byte> Payload)
			{
				Ts = default(long);
				Channel = default(byte);
				Payload = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class QualityUpdatedTransportPeerPacket : TransportPeerPacket, IEquatable<QualityUpdatedTransportPeerPacket>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public int RoundTripTime { get; set; }

			public float PacketLoss { get; set; }

			public int Mtu { get; set; }

			public QualityUpdatedTransportPeerPacket(int RoundTripTime, float PacketLoss, int Mtu)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(QualityUpdatedTransportPeerPacket left, QualityUpdatedTransportPeerPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(QualityUpdatedTransportPeerPacket left, QualityUpdatedTransportPeerPacket right)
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
			public sealed override bool Equals(TransportPeerPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(QualityUpdatedTransportPeerPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected QualityUpdatedTransportPeerPacket(QualityUpdatedTransportPeerPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int RoundTripTime, out float PacketLoss, out int Mtu)
			{
				RoundTripTime = default(int);
				PacketLoss = default(float);
				Mtu = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class StatisticUpdatedTransportPeerPacket : TransportPeerPacket, IEquatable<StatisticUpdatedTransportPeerPacket>
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public int PacketsSent { get; set; }

			public int PacketsLost { get; set; }

			public int IncomingDataTotal { get; set; }

			public int OutgoingDataTotal { get; set; }

			public StatisticUpdatedTransportPeerPacket(int PacketsSent, int PacketsLost, int IncomingDataTotal, int OutgoingDataTotal)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(StatisticUpdatedTransportPeerPacket left, StatisticUpdatedTransportPeerPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(StatisticUpdatedTransportPeerPacket left, StatisticUpdatedTransportPeerPacket right)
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
			public sealed override bool Equals(TransportPeerPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(StatisticUpdatedTransportPeerPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected StatisticUpdatedTransportPeerPacket(StatisticUpdatedTransportPeerPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int PacketsSent, out int PacketsLost, out int IncomingDataTotal, out int OutgoingDataTotal)
			{
				PacketsSent = default(int);
				PacketsLost = default(int);
				IncomingDataTotal = default(int);
				OutgoingDataTotal = default(int);
			}
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(TransportPeerPacket left, TransportPeerPacket right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(TransportPeerPacket left, TransportPeerPacket right)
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
		public virtual bool Equals(TransportPeerPacket other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TransportPeerPacket(TransportPeerPacket original)
		{
		}

		protected TransportPeerPacket()
		{
		}
	}
}
