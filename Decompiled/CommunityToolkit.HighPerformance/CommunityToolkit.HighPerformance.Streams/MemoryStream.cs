using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.HighPerformance.Streams;

internal static class MemoryStream
{
	public static Stream Create(ReadOnlyMemory<byte> memory, bool isReadOnly)
	{
		return null;
	}

	public static Stream Create(IMemoryOwner<byte> memoryOwner)
	{
		return null;
	}

	private static Stream ThrowNotSupportedExceptionForInvalidMemory()
	{
		return null;
	}

	public static Exception GetNotSupportedException()
	{
		return null;
	}

	public static void ThrowNotSupportedException()
	{
	}

	public static void ThrowArgumentExceptionForEndOfStreamOnWrite()
	{
	}

	public static long ThrowArgumentExceptionForSeekOrigin()
	{
		return 0L;
	}

	private static void ThrowArgumentOutOfRangeExceptionForPosition()
	{
	}

	private static void ThrowArgumentNullExceptionForBuffer()
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForOffset()
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForCount()
	{
	}

	private static void ThrowArgumentExceptionForLength()
	{
	}

	private static void ThrowObjectDisposedException()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ValidatePosition(long position, int length)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ValidatePosition(long position, long length)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ValidateBuffer([NotNull] byte[]? buffer, int offset, int count)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ValidateCanWrite(bool canWrite)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ValidateDisposed(bool disposed)
	{
	}
}
internal class MemoryStream<TSource> : Stream where TSource : struct, ISpanOwner
{
	private readonly bool isReadOnly;

	private TSource source;

	private int position;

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

	public MemoryStream(TSource source, bool isReadOnly)
	{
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

	public sealed override Task WriteAsync(byte[]? buffer, int offset, int count, CancellationToken cancellationToken)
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

	public sealed override void CopyTo(Stream destination, int bufferSize)
	{
	}

	public sealed override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public sealed override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public sealed override int Read(Span<byte> buffer)
	{
		return 0;
	}

	public sealed override void Write(ReadOnlySpan<byte> buffer)
	{
	}
}
