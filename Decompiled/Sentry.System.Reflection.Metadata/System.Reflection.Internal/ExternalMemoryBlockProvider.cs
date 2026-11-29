using System.IO;

namespace System.Reflection.Internal;

internal sealed class ExternalMemoryBlockProvider : MemoryBlockProvider
{
	private unsafe byte* _memory;

	private int _size;

	public override int Size => 0;

	public unsafe byte* Pointer => null;

	public unsafe ExternalMemoryBlockProvider(byte* memory, int size)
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

	protected override void Dispose(bool disposing)
	{
	}
}
