using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ModuleRefTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _NameOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ModuleRefTableReader(int numberOfRows, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal StringHandle GetName(ModuleReferenceHandle handle)
	{
		return default;
	}
}
