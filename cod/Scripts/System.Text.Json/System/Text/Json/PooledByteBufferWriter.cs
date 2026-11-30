using System.IO.Pipelines;
using System.Net;

namespace System.Text.Json
{
	internal sealed class PooledByteBufferWriter : PipeWriter, IDisposable
	{
		private ArrayBuffer _buffer;

		public ReadOnlySpan<byte> WrittenSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<byte>);
			}
		}

		public override long UnflushedBytes
		{
			get
			{
				return 0L;
			}
		}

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
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<byte>);
		}

		public override Span<byte> GetSpan(int sizeHint = 256)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<byte>);
		}
	}
}
