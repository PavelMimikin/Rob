namespace System.Buffers;

internal sealed class ArrayBufferWriter<T> : IBufferWriter<T>
{
	private T[] _buffer;

	private int _index;

	public ReadOnlyMemory<T> WrittenMemory => default;

	public int WrittenCount => 0;

	public int FreeCapacity => 0;

	public void Clear()
	{
	}

	public void Advance(int count)
	{
	}

	public Memory<T> GetMemory(int sizeHint = 0)
	{
		return default;
	}

	public Span<T> GetSpan(int sizeHint = 0)
	{
		return default;
	}

	private void CheckAndResizeBuffer(int sizeHint)
	{
	}

	private static void ThrowInvalidOperationException_AdvancedTooFar(int capacity)
	{
	}

	private static void ThrowOutOfMemoryException(uint capacity)
	{
	}
}
