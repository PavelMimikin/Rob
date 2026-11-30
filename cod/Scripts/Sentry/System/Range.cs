using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace System
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal class Range : IEquatable<Range>
	{
		[Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public Index Start { get; set; }

		public Index End { get; set; }

		public static Range All
		{
			get
			{
				return null;
			}
		}

		public Range(Index Start, Index End)
		{
		}

		public override string ToString()
		{
			return null;
		}

		public static Range StartAt(Index start)
		{
			return null;
		}

		public static Range EndAt(Index end)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ValueTuple<int, int> GetOffsetAndLength(int length)
		{
			return default(ValueTuple<int, int>);
		}

		[NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(Range left, Range right)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(Range left, Range right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(Range other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Range([Nullable(1)] Range original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Index Start, out Index End)
		{
			Start = default(Index);
			End = default(Index);
		}
	}
}
