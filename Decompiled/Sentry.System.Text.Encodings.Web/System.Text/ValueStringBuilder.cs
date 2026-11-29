using System.Runtime.CompilerServices;

namespace System.Text;

internal ref struct ValueStringBuilder
{
	private char[] _arrayToReturnToPool = null;

	private Span<char> _chars = default;

	private int _pos = 0;

	public int Length
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Capacity => 0;

	public ref char this[int index]
	{
		get
		{
			throw null;
		}
	}

	public Span<char> RawChars => default;

	public ValueStringBuilder(Span<char> initialBuffer)
	{
	}

	public ValueStringBuilder(int initialCapacity)
	{
	}

	public void EnsureCapacity(int capacity)
	{
	}

	public ref char GetPinnableReference()
	{
		throw null;
	}

	public ref char GetPinnableReference(bool terminate)
	{
		throw null;
	}

	public override string ToString()
	{
		return null;
	}

	public ReadOnlySpan<char> AsSpan(bool terminate)
	{
		return default;
	}

	public ReadOnlySpan<char> AsSpan()
	{
		return default;
	}

	public ReadOnlySpan<char> AsSpan(int start)
	{
		return default;
	}

	public ReadOnlySpan<char> AsSpan(int start, int length)
	{
		return default;
	}

	public bool TryCopyTo(Span<char> destination, out int charsWritten)
	{
		charsWritten = default;
		return false;
	}

	public void Insert(int index, char value, int count)
	{
	}

	public void Insert(int index, string s)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Append(char c)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Append(string s)
	{
	}

	private void AppendSlow(string s)
	{
	}

	public void Append(char c, int count)
	{
	}

	public unsafe void Append(char* value, int length)
	{
	}

	public void Append(ReadOnlySpan<char> value)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Span<char> AppendSpan(int length)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GrowAndAppend(char c)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Grow(int additionalCapacityBeyondPos)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Dispose()
	{
	}
}
