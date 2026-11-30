using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Network.Client.NetworkProtocol
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ProtocolPacket : IEquatable<ProtocolPacket>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class AckProtocolPacket : ProtocolPacket, IEquatable<AckProtocolPacket>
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

			public int Id { get; set; }

			public IMemoryOwner<byte> Payload { get; set; }

			public AckProtocolPacket(int Id, IMemoryOwner<byte> Payload)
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
			public static bool operator !=(AckProtocolPacket left, AckProtocolPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AckProtocolPacket left, AckProtocolPacket right)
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
			public sealed override bool Equals(ProtocolPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AckProtocolPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AckProtocolPacket(AckProtocolPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int Id, out IMemoryOwner<byte> Payload)
			{
				Id = default(int);
				Payload = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class FailProtocolPacket : ProtocolPacket, IEquatable<FailProtocolPacket>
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

			public int Id { get; set; }

			public IMemoryOwner<byte> Payload { get; set; }

			public FailProtocolPacket(int Id, IMemoryOwner<byte> Payload)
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
			public static bool operator !=(FailProtocolPacket left, FailProtocolPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(FailProtocolPacket left, FailProtocolPacket right)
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
			public sealed override bool Equals(ProtocolPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(FailProtocolPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected FailProtocolPacket(FailProtocolPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int Id, out IMemoryOwner<byte> Payload)
			{
				Id = default(int);
				Payload = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class RequestProtocolPacket : ProtocolPacket, IEquatable<RequestProtocolPacket>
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

			public IMemoryOwner<byte> Payload { get; set; }

			public RequestProtocolPacket(IMemoryOwner<byte> Payload)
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
			public static bool operator !=(RequestProtocolPacket left, RequestProtocolPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RequestProtocolPacket left, RequestProtocolPacket right)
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
			public sealed override bool Equals(ProtocolPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RequestProtocolPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RequestProtocolPacket(RequestProtocolPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IMemoryOwner<byte> Payload)
			{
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
		public static bool operator !=(ProtocolPacket left, ProtocolPacket right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ProtocolPacket left, ProtocolPacket right)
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
		public virtual bool Equals(ProtocolPacket other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ProtocolPacket(ProtocolPacket original)
		{
		}

		protected ProtocolPacket()
		{
		}
	}
}
