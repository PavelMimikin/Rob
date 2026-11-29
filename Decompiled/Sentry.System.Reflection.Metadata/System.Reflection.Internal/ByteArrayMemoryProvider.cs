using System.Collections.Immutable;
using System.IO;

namespace System.Reflection.Internal;

internal sealed class ByteArrayMemoryProvider : MemoryBlockProvider
{
	private readonly ImmutableArray<byte> _array;

	private PinnedObject _pinned;

	public override int Size => 0;

	public ImmutableArray<byte> Array => default;

	internal unsafe byte* Pointer => null;

	public ByteArrayMemoryProvider(ImmutableArray<byte> array)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	protected override AbstractMemoryBlock GetMemoryBlockImpl(int start, int size)
	{
		return null;
	}

	public override Stream GetStream(out StreamConstraints constraints)
	{
		constraints = default;
		return null;
	}
}
