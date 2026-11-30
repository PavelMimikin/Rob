using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.HighPerformance.Streams
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class MemoryStream
	{
		[NullableContext(0)]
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
		[NullableContext(2)]
		public static void ValidateBuffer([NotNull] byte[] buffer, int offset, int count)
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

		[NullableContext(1)]
		public sealed override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			return null;
		}

		public sealed override void Flush()
		{
		}

		[NullableContext(1)]
		public sealed override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(1)]
		public sealed override Task<int> ReadAsync([Nullable(2)] byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(1)]
		public sealed override Task WriteAsync([Nullable(2)] byte[] buffer, int offset, int count, CancellationToken cancellationToken)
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

		[NullableContext(2)]
		public sealed override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public sealed override int ReadByte()
		{
			return 0;
		}

		[NullableContext(2)]
		public sealed override void Write(byte[] buffer, int offset, int count)
		{
		}

		public sealed override void WriteByte(byte value)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		[NullableContext(1)]
		public sealed override void CopyTo(Stream destination, int bufferSize)
		{
		}

		public virtual sealed ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<int>);
		}

		public virtual sealed ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask);
		}

		public virtual sealed int Read(Span<byte> buffer)
		{
			return 0;
		}

		public virtual sealed void Write(ReadOnlySpan<byte> buffer)
		{
		}
	}
}
