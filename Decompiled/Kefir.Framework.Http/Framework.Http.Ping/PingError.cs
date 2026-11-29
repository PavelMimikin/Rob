using System;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Http.Ping;

public abstract record PingError
{
	public record Failed(IPStatus Status) : PingError(null)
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

		public IPStatus Status { get; set; }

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
		public virtual bool Equals(Failed? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Failed(Failed original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IPStatus Status)
		{
			Status = default;
		}
	}

	public record Exception(System.Exception Value) : PingError(null)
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

		public System.Exception Value { get; set; }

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
		public virtual bool Equals(Exception? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Exception(Exception original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out System.Exception Value)
		{
			Value = null;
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
	public virtual bool Equals(PingError? other)
	{
		return false;
	}
}
