using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.HighPerformance.Streams;

internal sealed class ReadOnlySequenceStream : Stream
{
	private readonly ReadOnlySequence<byte> source;

	private long position;

	private bool disposed;

	public sealed override bool CanRead
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public sealed override bool CanSeek
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public sealed override bool CanWrite
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public sealed override long Length
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0L;
		}
	}

	public sealed override long Position
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0L;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
		}
	}

	public ReadOnlySequenceStream(ReadOnlySequence<byte> source)
	{
	}

	public static Stream Create(ReadOnlySequence<byte> sequence)
	{
		return null;
	}

	public sealed override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
	{
		return null;
	}

	public sealed override void Flush()
	{
	}

	public sealed override Task FlushAsync(CancellationToken cancellationToken)
	{
		return null;
	}

	public sealed override Task<int> ReadAsync(byte[]? buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	public sealed override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		return null;
	}

	public sealed override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
	{
		return null;
	}

	public sealed override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public sealed override void SetLength(long value)
	{
	}

	public sealed override int Read(byte[]? buffer, int offset, int count)
	{
		return 0;
	}

	public sealed override int ReadByte()
	{
		return 0;
	}

	public sealed override void Write(byte[]? buffer, int offset, int count)
	{
	}

	public sealed override void WriteByte(byte value)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}
}
