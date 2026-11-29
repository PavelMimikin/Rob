using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Network.Client.NetworkPeer;

public abstract record NetworkPeerPacket
{
	public record DisconnectedNetworkPeerPacket(long Ts, int Reason) : NetworkPeerPacket(null)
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
		public virtual bool Equals(DisconnectedNetworkPeerPacket? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DisconnectedNetworkPeerPacket(DisconnectedNetworkPeerPacket original)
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

	public record ReceivedNetworkPeerPacket(long Ts, IMemoryOwner<byte> Payload) : NetworkPeerPacket(null)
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
		public virtual bool Equals(ReceivedNetworkPeerPacket? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ReceivedNetworkPeerPacket(ReceivedNetworkPeerPacket original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out IMemoryOwner<byte> Payload)
		{
			Ts = default;
			Payload = null;
		}
	}

	public record UnreliableReceivedNetworkPeerPacket(long Ts, IMemoryOwner<byte> Payload) : NetworkPeerPacket(null)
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
		public virtual bool Equals(UnreliableReceivedNetworkPeerPacket? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected UnreliableReceivedNetworkPeerPacket(UnreliableReceivedNetworkPeerPacket original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out IMemoryOwner<byte> Payload)
		{
			Ts = default;
			Payload = null;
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
	public virtual bool Equals(NetworkPeerPacket? other)
	{
		return false;
	}
}
