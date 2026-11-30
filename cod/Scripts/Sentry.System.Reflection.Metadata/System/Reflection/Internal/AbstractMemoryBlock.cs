using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace System.Reflection.Internal
{
	internal abstract class AbstractMemoryBlock : IDisposable
	{
		public unsafe abstract byte* Pointer { get; }

		public abstract int Size { get; }

		public System.Reflection.Metadata.BlobReader GetReader()
		{
			return default(System.Reflection.Metadata.BlobReader);
		}

		public virtual System.Collections.Immutable.ImmutableArray<byte> GetContentUnchecked(int start, int length)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		public abstract void Dispose();
	}
}
