using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal readonly struct Rune : IComparable, IComparable<Rune>, IEquatable<Rune>
{
	private readonly uint _value = 0u;

	public bool IsAscii => false;

	public bool IsBmp => false;

	public int Value => 0;

	public Rune(int value)
	{
	}

	[CLSCompliant(false)]
	public Rune(uint value)
	{
	}

	public static bool operator ==(Rune left, Rune right)
	{
		return false;
	}

	public int CompareTo(Rune other)
	{
		return 0;
	}

	public override bool Equals([NotNullWhen(true)] object obj)
	{
		return false;
	}

	public bool Equals(Rune other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryEncodeToUtf8(Span<byte> destination, out int bytesWritten)
	{
		bytesWritten = default;
		return false;
	}

	private static bool TryEncodeToUtf8(Rune value, Span<byte> destination, out int bytesWritten)
	{
		bytesWritten = default;
		return false;
	}

	int IComparable.CompareTo(object obj)
	{
		return 0;
	}
}
