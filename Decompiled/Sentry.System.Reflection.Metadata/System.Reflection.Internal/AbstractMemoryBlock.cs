using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace System.Reflection.Internal;

internal abstract class AbstractMemoryBlock : IDisposable
{
	public unsafe abstract byte* Pointer { get; }

	public abstract int Size { get; }

	public BlobReader GetReader()
	{
		return default;
	}

	public virtual ImmutableArray<byte> GetContentUnchecked(int start, int length)
	{
		return default;
	}

	public abstract void Dispose();
}
