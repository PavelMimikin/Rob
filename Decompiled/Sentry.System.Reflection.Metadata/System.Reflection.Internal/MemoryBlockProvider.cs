using System.IO;

namespace System.Reflection.Internal;

internal abstract class MemoryBlockProvider : IDisposable
{
	public abstract int Size { get; }

	public AbstractMemoryBlock GetMemoryBlock()
	{
		return null;
	}

	public AbstractMemoryBlock GetMemoryBlock(int start, int size)
	{
		return null;
	}

	protected abstract AbstractMemoryBlock GetMemoryBlockImpl(int start, int size);

	public abstract Stream GetStream(out StreamConstraints constraints);

	protected abstract void Dispose(bool disposing);

	public void Dispose()
	{
	}
}
