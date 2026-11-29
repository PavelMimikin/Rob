using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClientCore.Models.DelayedResponsesModel;

public abstract record DelayedResponse<T> where T : notnull
{
	public record TimeoutError() : DelayedResponse<T>((DelayedResponse<T>)null)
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
		public virtual bool Equals(TimeoutError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TimeoutError(TimeoutError original)
			: base((DelayedResponse<T>)null)
		{
		}
	}

	public record ParseError() : DelayedResponse<T>((DelayedResponse<T>)null)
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
		public virtual bool Equals(ParseError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ParseError(ParseError original)
			: base((DelayedResponse<T>)null)
		{
		}
	}

	public record ClearError() : DelayedResponse<T>((DelayedResponse<T>)null)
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
		public virtual bool Equals(ClearError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClearError(ClearError original)
			: base((DelayedResponse<T>)null)
		{
		}
	}

	public record Result(T Value) : DelayedResponse<T>((DelayedResponse<T>)null)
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

		public T Value { get; set; }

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
		public virtual bool Equals(Result? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Result(Result original)
			: base((DelayedResponse<T>)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out T Value)
		{
			Value = default;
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
	public virtual bool Equals(DelayedResponse<T>? other)
	{
		return false;
	}
}
