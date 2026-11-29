namespace System.Reflection.Internal;

internal sealed class ExternalMemoryBlock : AbstractMemoryBlock
{
	private readonly object _memoryOwner;

	private unsafe byte* _buffer;

	private int _size;

	public unsafe override byte* Pointer => null;

	public override int Size => 0;

	public unsafe ExternalMemoryBlock(object memoryOwner, byte* buffer, int size)
	{
	}

	public override void Dispose()
	{
	}
}
