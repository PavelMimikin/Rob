using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct UserStringHeap(MemoryBlock block)
{
	internal readonly MemoryBlock Block = default;

	internal string GetString(UserStringHandle handle)
	{
		return null;
	}

	internal UserStringHandle GetNextHandle(UserStringHandle handle)
	{
		return default;
	}
}
