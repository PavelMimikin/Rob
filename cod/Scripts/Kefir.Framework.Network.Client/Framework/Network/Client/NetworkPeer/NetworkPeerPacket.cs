using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Network.Client.NetworkPeer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class NetworkPeerPacket : IEquatable<NetworkPeerPacket>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class DisconnectedNetworkPeerPacket : NetworkPeerPacket, IEquatable<DisconnectedNetworkPeerPacket>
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

			public DisconnectedNetworkPeerPacket(long Ts, int Reason)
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
			public static bool operator !=(DisconnectedNetworkPeerPacket left, DisconnectedNetworkPeerPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DisconnectedNetworkPeerPacket left, DisconnectedNetworkPeerPacket right)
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
			public sealed override bool Equals(NetworkPeerPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(DisconnectedNetworkPeerPacket other)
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
				Ts = default(long);
				Reason = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ReceivedNetworkPeerPacket : NetworkPeerPacket, IEquatable<ReceivedNetworkPeerPacket>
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

			public ReceivedNetworkPeerPacket(long Ts, IMemoryOwner<byte> Payload)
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
			public static bool operator !=(ReceivedNetworkPeerPacket left, ReceivedNetworkPeerPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ReceivedNetworkPeerPacket left, ReceivedNetworkPeerPacket right)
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
			public sealed override bool Equals(NetworkPeerPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ReceivedNetworkPeerPacket other)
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
				Ts = default(long);
				Payload = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class UnreliableReceivedNetworkPeerPacket : NetworkPeerPacket, IEquatable<UnreliableReceivedNetworkPeerPacket>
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

			public UnreliableReceivedNetworkPeerPacket(long Ts, IMemoryOwner<byte> Payload)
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
			public static bool operator !=(UnreliableReceivedNetworkPeerPacket left, UnreliableReceivedNetworkPeerPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(UnreliableReceivedNetworkPeerPacket left, UnreliableReceivedNetworkPeerPacket right)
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
			public sealed override bool Equals(NetworkPeerPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(UnreliableReceivedNetworkPeerPacket other)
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
				Ts = default(long);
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
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(NetworkPeerPacket left, NetworkPeerPacket right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(NetworkPeerPacket left, NetworkPeerPacket right)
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
		public virtual bool Equals(NetworkPeerPacket other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NetworkPeerPacket(NetworkPeerPacket original)
		{
		}

		protected NetworkPeerPacket()
		{
		}
	}
}
