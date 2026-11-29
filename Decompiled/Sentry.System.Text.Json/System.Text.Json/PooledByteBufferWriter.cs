using System.Buffers;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json;

internal sealed class PooledByteBufferWriter : IBufferWriter<byte>, IDisposable
{
	private byte[] _rentedBuffer;

	private int _index;

	private const int MinimumBufferSize = 256;

	public const int MaximumBufferSize = 2147483591;

	public ReadOnlyMemory<byte> WrittenMemory => default;

	public int WrittenCount => 0;

	public int Capacity => 0;

	public int FreeCapacity => 0;

	private PooledByteBufferWriter()
	{
	}

	public PooledByteBufferWriter(int initialCapacity)
	{
	}

	public void Clear()
	{
	}

	public void ClearAndReturnBuffers()
	{
	}

	private void ClearHelper()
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

	public void Advance(int count)
	{
	}

	public Memory<byte> GetMemory(int sizeHint = 256)
	{
		return default;
	}

	public Span<byte> GetSpan(int sizeHint = 256)
	{
		return default;
	}

	internal Task WriteToStreamAsync(Stream destination, CancellationToken cancellationToken)
	{
		return null;
	}

	internal void WriteToStream(Stream destination)
	{
	}

	private void CheckAndResizeBuffer(int sizeHint)
	{
	}
}
