using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.HighPerformance.Streams;

internal sealed class IBufferWriterStream<TWriter> : Stream where TWriter : struct, IBufferWriter<byte>
{
	private readonly TWriter bufferWriter;

	private bool disposed;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public override long Length => 0L;

	public override long Position
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public IBufferWriterStream(TWriter bufferWriter)
	{
	}

	public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
	{
		return null;
	}

	public override void Flush()
	{
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task<int> ReadAsync(byte[]? buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	public override Task WriteAsync(byte[]? buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}

	public override int Read(byte[]? buffer, int offset, int count)
	{
		return 0;
	}

	public override int ReadByte()
	{
		return 0;
	}

	public override void Write(byte[]? buffer, int offset, int count)
	{
	}

	public override void WriteByte(byte value)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void CopyTo(Stream destination, int bufferSize)
	{
	}

	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public override int Read(Span<byte> buffer)
	{
		return 0;
	}

	public override void Write(ReadOnlySpan<byte> buffer)
	{
	}
}
