using System.Buffers;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json
{
	internal sealed class PooledByteBufferWriter : IBufferWriter<byte>, IDisposable
	{
		private byte[] _rentedBuffer;

		private int _index;

		private const int MinimumBufferSize = 256;

		public const int MaximumBufferSize = 2147483591;

		public ReadOnlyMemory<byte> WrittenMemory
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlyMemory<byte>);
			}
		}

		public int WrittenCount
		{
			get
			{
				return 0;
			}
		}

		public int Capacity
		{
			get
			{
				return 0;
			}
		}

		public int FreeCapacity
		{
			get
			{
				return 0;
			}
		}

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
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<byte>);
		}

		public Span<byte> GetSpan(int sizeHint = 256)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<byte>);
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
}
