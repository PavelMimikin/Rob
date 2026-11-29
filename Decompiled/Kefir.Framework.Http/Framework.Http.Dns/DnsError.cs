using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Http.Dns;

public abstract record DnsError
{
	public record Timeout() : DnsError(null)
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
		public virtual bool Equals(Timeout? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Timeout(Timeout original)
			: base(null)
		{
		}
	}

	public record Exception(System.Exception Value) : DnsError(null)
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
	public virtual bool Equals(DnsError? other)
	{
		return false;
	}
}
