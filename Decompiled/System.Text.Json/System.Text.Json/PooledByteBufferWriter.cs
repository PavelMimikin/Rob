using System.IO.Pipelines;
using System.Net;

namespace System.Text.Json;

internal sealed class PooledByteBufferWriter : PipeWriter, IDisposable
{
	private ArrayBuffer _buffer;

	public ReadOnlySpan<byte> WrittenSpan => default;

	public override long UnflushedBytes => 0L;

	public PooledByteBufferWriter(int initialCapacity)
	{
	}

	public void ClearAndReturnBuffers()
	{
	}

	public void Dispose()
	{
	}

	public void InitializeEmptyInstance(int initialCapacity)
	{
	}

	public static PooledByteBufferWriter CreateEmptyInstanceForCaching()
	{
		return null;
	}

	public override void Advance(int count)
	{
	}

	public override Memory<byte> GetMemory(int sizeHint = 256)
	{
		return default;
	}

	public override Span<byte> GetSpan(int sizeHint = 256)
	{
		return default;
	}
}
