using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct MethodPtrTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsMethodTableRowRefSizeSmall = false;

	private readonly int _MethodOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal MethodPtrTableReader(int numberOfRows, int methodTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal MethodDefinitionHandle GetMethodFor(int rowId)
	{
		return default;
	}

	internal int GetRowIdForMethodDefRow(int methodDefRowId)
	{
		return 0;
	}
}
