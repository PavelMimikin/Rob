using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

[ExcludeFromCodeCoverage]
[DebuggerNonUserCode]
internal readonly struct Index : IEquatable<Index>
{
	private readonly int _value = 0;

	public static Index Start => default;

	public static Index End => default;

	public int Value => 0;

	public bool IsFromEnd => false;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Index(int value, bool fromEnd = false)
	{
	}

	private Index(int value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Index FromStart(int value)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Index FromEnd(int value)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int GetOffset(int length)
	{
		return 0;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public bool Equals(Index other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static implicit operator Index(int value)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	private string ToStringFromEnd()
	{
		return null;
	}
}
