using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CommunityToolkit.HighPerformance.Streams
{
	internal sealed class IBufferWriterStream<TWriter> : Stream where TWriter : struct, IBufferWriter<byte>
	{
		private readonly TWriter bufferWriter;

		private bool disposed;

		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		public override bool CanWrite
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return false;
			}
		}

		public override long Length
		{
			get
			{
				return 0L;
			}
		}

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

		[NullableContext(1)]
		public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			return null;
		}

		public override void Flush()
		{
		}

		[NullableContext(1)]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(1)]
		public override Task<int> ReadAsync([Nullable(2)] byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(1)]
		public override Task WriteAsync([Nullable(2)] byte[] buffer, int offset, int count, CancellationToken cancellationToken)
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

		[NullableContext(2)]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public override int ReadByte()
		{
			return 0;
		}

		[NullableContext(2)]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		public override void WriteByte(byte value)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		[NullableContext(1)]
		public override void CopyTo(Stream destination, int bufferSize)
		{
		}

		public ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask<int>);
		}

		public ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask);
		}

		public int Read(Span<byte> buffer)
		{
			return 0;
		}

		public void Write(ReadOnlySpan<byte> buffer)
		{
		}
	}
}
