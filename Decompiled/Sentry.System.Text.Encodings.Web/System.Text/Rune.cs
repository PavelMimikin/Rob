using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text;

internal readonly struct Rune : IEquatable<Rune>
{
	private const int MaxUtf16CharsPerRune = 2;

	private const char HighSurrogateStart = '\ud800';

	private const char LowSurrogateStart = '\udc00';

	private const int HighSurrogateRange = 1023;

	private readonly uint _value = 0u;

	public bool IsAscii => false;

	public bool IsBmp => false;

	public static Rune ReplacementChar => default;

	public int Utf16SequenceLength => 0;

	public int Value => 0;

	public Rune(uint value)
	{
	}

	public Rune(int value)
	{
	}

	private Rune(uint scalarValue, bool _)
	{
	}

	public static bool operator ==(Rune left, Rune right)
	{
		return false;
	}

	public static bool operator !=(Rune left, Rune right)
	{
		return false;
	}

	public static bool IsControl(Rune value)
	{
		return false;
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

	public bool TryEncodeToUtf16(Span<char> destination, out int charsWritten)
	{
		charsWritten = default;
		return false;
	}

	public bool TryEncodeToUtf8(Span<byte> destination, out int bytesWritten)
	{
		bytesWritten = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static Rune UnsafeCreate(uint scalarValue)
	{
		return default;
	}
}
