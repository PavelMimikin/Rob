using System.Buffers;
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

	public static Rune ReplacementChar => default;

	public int Utf16SequenceLength => 0;

	public int Value => 0;

	public Rune(int value)
	{
	}

	[CLSCompliant(false)]
	public Rune(uint value)
	{
	}

	private Rune(uint scalarValue, bool _)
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

	public static OperationStatus DecodeFromUtf16(ReadOnlySpan<char> source, out Rune result, out int charsConsumed)
	{
		result = default;
		charsConsumed = default;
		return OperationStatus.Done;
	}

	public static OperationStatus DecodeFromUtf8(ReadOnlySpan<byte> source, out Rune result, out int bytesConsumed)
	{
		result = default;
		bytesConsumed = default;
		return OperationStatus.Done;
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

	public static bool TryCreate(char ch, out Rune result)
	{
		result = default;
		return false;
	}

	public static bool TryCreate(char highSurrogate, char lowSurrogate, out Rune result)
	{
		result = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryEncodeToUtf16(Span<char> destination, out int charsWritten)
	{
		charsWritten = default;
		return false;
	}

	private static bool TryEncodeToUtf16(Rune value, Span<char> destination, out int charsWritten)
	{
		charsWritten = default;
		return false;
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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static Rune UnsafeCreate(uint scalarValue)
	{
		return default;
	}

	public static bool IsControl(Rune value)
	{
		return false;
	}

	int IComparable.CompareTo(object obj)
	{
		return 0;
	}
}
