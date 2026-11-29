using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClientCore.Payments;

public abstract record PaymentError(string Reason)
{
	public record Error(string Reason) : PaymentError((string)null)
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
		public virtual bool Equals(Error? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Error(Error original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record BannedError(string Slug, string Reason) : PaymentError((string)null)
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

		public string Slug { get; set; }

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
		public virtual bool Equals(BannedError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BannedError(BannedError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Slug, out string Reason)
		{
			Slug = null;
			Reason = null;
		}
	}

	public record RejectedError(string Slug, string Reason) : PaymentError((string)null)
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

		public string Slug { get; set; }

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
		public virtual bool Equals(RejectedError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RejectedError(RejectedError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Slug, out string Reason)
		{
			Slug = null;
			Reason = null;
		}
	}

	public record StoreUnavailableError(string Reason) : PaymentError((string)null)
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
		public virtual bool Equals(StoreUnavailableError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StoreUnavailableError(StoreUnavailableError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out string Reason)
		{
			Reason = null;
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

	public string Reason { get; set; }

	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(PaymentError? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected PaymentError(PaymentError original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Reason)
	{
		Reason = null;
	}
}
