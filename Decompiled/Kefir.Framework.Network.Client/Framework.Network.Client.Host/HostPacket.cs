using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Network.Client.Host;

public abstract record HostPacket
{
	public record StoppedHostPacket() : HostPacket(null)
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
		public virtual bool Equals(StoppedHostPacket? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StoppedHostPacket(StoppedHostPacket original)
			: base(null)
		{
		}
	}

	public record ErrorHostPacket(int ErrorCode) : HostPacket(null)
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

		public int ErrorCode { get; set; }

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
		public virtual bool Equals(ErrorHostPacket? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ErrorHostPacket(ErrorHostPacket original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ErrorCode)
		{
			ErrorCode = default;
		}
	}

	public record ExceptionHostPacket(Exception Exception) : HostPacket(null)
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

		public Exception Exception { get; set; }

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
		public virtual bool Equals(ExceptionHostPacket? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ExceptionHostPacket(ExceptionHostPacket original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Exception Exception)
		{
			Exception = null;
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
	public virtual bool Equals(HostPacket? other)
	{
		return false;
	}
}
