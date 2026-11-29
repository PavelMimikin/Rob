using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace System;

[ExcludeFromCodeCoverage]
[DebuggerNonUserCode]
internal record Range(Index Start, Index End)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public Index Start { get; set; }

	public Index End { get; set; }

	public static Range All => null;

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
	public (int, int) GetOffsetAndLength(int length)
	{
		return default;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(Range? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected Range(Range original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Index Start, out Index End)
	{
		Start = default;
		End = default;
	}
}
