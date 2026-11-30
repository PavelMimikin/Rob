using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClientCore.Models.DelayedResponsesModel
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class DelayedResponse<T> : IEquatable<DelayedResponse<T>>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class TimeoutError : DelayedResponse<T>, IEquatable<TimeoutError>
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
			public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] TimeoutError left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] TimeoutError right)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] TimeoutError left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] TimeoutError right)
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
			public sealed override bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> other)
			{
				return false;
			}

			[CompilerGenerated]
			public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] TimeoutError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected TimeoutError([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] TimeoutError original)
				: base((DelayedResponse<T>)null)
			{
			}

			public TimeoutError()
				: base((DelayedResponse<T>)null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ParseError : DelayedResponse<T>, IEquatable<ParseError>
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
			public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ParseError left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ParseError right)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ParseError left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ParseError right)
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
			public sealed override bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> other)
			{
				return false;
			}

			[CompilerGenerated]
			public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ParseError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ParseError([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] ParseError original)
				: base((DelayedResponse<T>)null)
			{
			}

			public ParseError()
				: base((DelayedResponse<T>)null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ClearError : DelayedResponse<T>, IEquatable<ClearError>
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
			public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ClearError left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ClearError right)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ClearError left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ClearError right)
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
			public sealed override bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> other)
			{
				return false;
			}

			[CompilerGenerated]
			public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ClearError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ClearError([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] ClearError original)
				: base((DelayedResponse<T>)null)
			{
			}

			public ClearError()
				: base((DelayedResponse<T>)null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Result : DelayedResponse<T>, IEquatable<Result>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public T Value { get; set; }

			public Result(T Value)
				: base((DelayedResponse<T>)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Result left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Result right)
			{
				return false;
			}

			[CompilerGenerated]
			public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Result left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Result right)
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
			public sealed override bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> other)
			{
				return false;
			}

			[CompilerGenerated]
			public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] Result other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Result([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] Result original)
				: base((DelayedResponse<T>)null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out T Value)
			{
				Value = default(T);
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
		public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> right)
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
		public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] DelayedResponse<T> other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DelayedResponse([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] DelayedResponse<T> original)
		{
		}

		protected DelayedResponse()
		{
		}
	}
}
