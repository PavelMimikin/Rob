using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Http.Protocol
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ProtocolError<T> : IEquatable<ProtocolError<T>>
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public sealed class NoResponse : ProtocolError<T>, IEquatable<NoResponse>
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

			public NoResponse(string Message)
				: base((ProtocolError<T>)null)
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

			[CompilerGenerated]
			public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] NoResponse left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] NoResponse right)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] NoResponse left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] NoResponse right)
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

			[CompilerGenerated]
			public sealed override bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })] ProtocolError<T> other)
			{
				return false;
			}

			[CompilerGenerated]
			public bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] NoResponse other)
			{
				return false;
			}

			[CompilerGenerated]
			private NoResponse([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] NoResponse original)
				: base((ProtocolError<T>)null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Message)
			{
				Message = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public sealed class UnexpectedStatus : ProtocolError<T>, IEquatable<UnexpectedStatus>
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

			public UnexpectedStatus(int StatusCode, string Content)
				: base((ProtocolError<T>)null)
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

			[CompilerGenerated]
			public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] UnexpectedStatus left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] UnexpectedStatus right)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] UnexpectedStatus left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] UnexpectedStatus right)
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

			[CompilerGenerated]
			public sealed override bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })] ProtocolError<T> other)
			{
				return false;
			}

			[CompilerGenerated]
			public bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] UnexpectedStatus other)
			{
				return false;
			}

			[CompilerGenerated]
			private UnexpectedStatus([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] UnexpectedStatus original)
				: base((ProtocolError<T>)null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int StatusCode, out string Content)
			{
				StatusCode = default(int);
				Content = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public sealed class InvalidFormat : ProtocolError<T>, IEquatable<InvalidFormat>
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

			public InvalidFormat(int StatusCode, string Content)
				: base((ProtocolError<T>)null)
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

			[CompilerGenerated]
			public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] InvalidFormat left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] InvalidFormat right)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] InvalidFormat left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] InvalidFormat right)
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

			[CompilerGenerated]
			public sealed override bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })] ProtocolError<T> other)
			{
				return false;
			}

			[CompilerGenerated]
			public bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] InvalidFormat other)
			{
				return false;
			}

			[CompilerGenerated]
			private InvalidFormat([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] InvalidFormat original)
				: base((ProtocolError<T>)null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int StatusCode, out string Content)
			{
				StatusCode = default(int);
				Content = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public sealed class Rejected : ProtocolError<T>, IEquatable<Rejected>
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

			public Rejected(T Error)
				: base((ProtocolError<T>)null)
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

			[CompilerGenerated]
			public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Rejected left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Rejected right)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Rejected left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Rejected right)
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

			[CompilerGenerated]
			public sealed override bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })] ProtocolError<T> other)
			{
				return false;
			}

			[CompilerGenerated]
			public bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Rejected other)
			{
				return false;
			}

			[CompilerGenerated]
			private Rejected([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] Rejected original)
				: base((ProtocolError<T>)null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out T Error)
			{
				Error = default(T);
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

		[CompilerGenerated]
		public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ProtocolError<T> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ProtocolError<T> right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ProtocolError<T> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ProtocolError<T> right)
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

		[CompilerGenerated]
		public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ProtocolError<T> other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ProtocolError([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] ProtocolError<T> original)
		{
		}

		protected ProtocolError()
		{
		}
	}
}
