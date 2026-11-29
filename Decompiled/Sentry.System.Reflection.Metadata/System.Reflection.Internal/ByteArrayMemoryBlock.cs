using System.Collections.Immutable;

namespace System.Reflection.Internal;

internal sealed class ByteArrayMemoryBlock : AbstractMemoryBlock
{
	private ByteArrayMemoryProvider _provider;

	private readonly int _start;

	private readonly int _size;

	public unsafe override byte* Pointer => null;

	public override int Size => 0;

	internal ByteArrayMemoryBlock(ByteArrayMemoryProvider provider, int start, int size)
	{
	}

	public override void Dispose()
	{
	}

	public override ImmutableArray<byte> GetContentUnchecked(int start, int length)
	{
		return default;
	}
}
