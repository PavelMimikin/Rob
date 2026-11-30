using System.Buffers;

namespace System.IO.Pipelines
{
	public abstract class PipeWriter : IBufferWriter<byte>
	{
		public virtual long UnflushedBytes
		{
			get
			{
				return 0L;
			}
		}

		public abstract void Advance(int bytes);

		public abstract Memory<byte> GetMemory(int sizeHint = 0);

		public abstract Span<byte> GetSpan(int sizeHint = 0);
	}
}
