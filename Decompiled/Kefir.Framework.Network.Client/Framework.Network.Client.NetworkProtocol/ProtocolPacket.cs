using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Network.Client.NetworkProtocol;

public abstract record ProtocolPacket
{
	public record AckProtocolPacket(int Id, IMemoryOwner<byte> Payload) : ProtocolPacket(null)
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
		public virtual bool Equals(AckProtocolPacket? other)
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
			Id = default;
			Payload = null;
		}
	}

	public record FailProtocolPacket(int Id, IMemoryOwner<byte> Payload) : ProtocolPacket(null)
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
		public virtual bool Equals(FailProtocolPacket? other)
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
			Id = default;
			Payload = null;
		}
	}

	public record RequestProtocolPacket(IMemoryOwner<byte> Payload) : ProtocolPacket(null)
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
		public virtual bool Equals(RequestProtocolPacket? other)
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
	public virtual bool Equals(ProtocolPacket? other)
	{
		return false;
	}
}
