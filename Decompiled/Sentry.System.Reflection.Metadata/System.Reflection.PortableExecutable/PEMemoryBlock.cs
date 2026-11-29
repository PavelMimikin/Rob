using System.Collections.Immutable;
using System.Reflection.Internal;
using System.Reflection.Metadata;

namespace System.Reflection.PortableExecutable;

internal readonly struct PEMemoryBlock
{
	private readonly AbstractMemoryBlock _block = null;

	private readonly int _offset = 0;

	public unsafe byte* Pointer => null;

	public int Length => 0;

	internal PEMemoryBlock(AbstractMemoryBlock block, int offset = 0)
	{
	}

	public BlobReader GetReader()
	{
		return default;
	}

	public BlobReader GetReader(int start, int length)
	{
		return default;
	}

	public ImmutableArray<byte> GetContent()
	{
		return default;
	}

	public ImmutableArray<byte> GetContent(int start, int length)
	{
		return default;
	}
}
