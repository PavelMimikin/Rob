using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Http.Protocol;

public abstract record ProtocolError<T> where T : notnull
{
	public sealed record NoResponse(string Message) : ProtocolError<T>((ProtocolError<T>)null)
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

		public string Message { get; set; }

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
		public bool Equals(ProtocolError<T>.NoResponse? other)
		{
			return false;
		}

		[CompilerGenerated]
		private NoResponse(ProtocolError<T>.NoResponse original)
			: base((ProtocolError<T>)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Message)
		{
			Message = null;
		}
	}

	public sealed record UnexpectedStatus(int StatusCode, string Content) : ProtocolError<T>((ProtocolError<T>)null)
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

		public int StatusCode { get; set; }

		public string Content { get; set; }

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
		public bool Equals(ProtocolError<T>.UnexpectedStatus? other)
		{
			return false;
		}

		[CompilerGenerated]
		private UnexpectedStatus(ProtocolError<T>.UnexpectedStatus original)
			: base((ProtocolError<T>)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int StatusCode, out string Content)
		{
			StatusCode = default;
			Content = null;
		}
	}

	public sealed record InvalidFormat(int StatusCode, string Content) : ProtocolError<T>((ProtocolError<T>)null)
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

		public int StatusCode { get; set; }

		public string Content { get; set; }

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
		public bool Equals(ProtocolError<T>.InvalidFormat? other)
		{
			return false;
		}

		[CompilerGenerated]
		private InvalidFormat(ProtocolError<T>.InvalidFormat original)
			: base((ProtocolError<T>)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int StatusCode, out string Content)
		{
			StatusCode = default;
			Content = null;
		}
	}

	public sealed record Rejected(T Error) : ProtocolError<T>((ProtocolError<T>)null)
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

		public T Error { get; set; }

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
		public bool Equals(ProtocolError<T>.Rejected? other)
		{
			return false;
		}

		[CompilerGenerated]
		private Rejected(ProtocolError<T>.Rejected original)
			: base((ProtocolError<T>)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out T Error)
		{
			Error = default;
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
	public virtual bool Equals(ProtocolError<T>? other)
	{
		return false;
	}
}
