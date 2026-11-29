using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Network.Client.TransportPeer;

public abstract record TransportPeerPacket
{
	public record ConnectedTransportPeerPacket(long Ts) : TransportPeerPacket(null)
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

		[CompilerGenerated]
		public virtual bool Equals(ConnectedTransportPeerPacket? other)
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
			Ts = default;
		}
	}

	public record DisconnectedTransportPeerPacket(long Ts, int Reason) : TransportPeerPacket(null)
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

		[CompilerGenerated]
		public virtual bool Equals(DisconnectedTransportPeerPacket? other)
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
			Ts = default;
			Reason = default;
		}
	}

	public record ReceivedTransportPeerPacket(long Ts, byte Channel, IMemoryOwner<byte> Payload) : TransportPeerPacket(null)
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

		[CompilerGenerated]
		public virtual bool Equals(ReceivedTransportPeerPacket? other)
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
			Ts = default;
			Channel = default;
			Payload = null;
		}
	}

	public record QualityUpdatedTransportPeerPacket(int RoundTripTime, float PacketLoss, int Mtu) : TransportPeerPacket(null)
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

		[CompilerGenerated]
		public virtual bool Equals(QualityUpdatedTransportPeerPacket? other)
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
			RoundTripTime = default;
			PacketLoss = default;
			Mtu = default;
		}
	}

	public record StatisticUpdatedTransportPeerPacket(int PacketsSent, int PacketsLost, int IncomingDataTotal, int OutgoingDataTotal) : TransportPeerPacket(null)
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

		[CompilerGenerated]
		public virtual bool Equals(StatisticUpdatedTransportPeerPacket? other)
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
			PacketsSent = default;
			PacketsLost = default;
			IncomingDataTotal = default;
			OutgoingDataTotal = default;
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
	public virtual bool Equals(TransportPeerPacket? other)
	{
		return false;
	}
}
