using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct FieldPtrTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsFieldTableRowRefSizeSmall = false;

	private readonly int _FieldOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal FieldPtrTableReader(int numberOfRows, int fieldTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal FieldDefinitionHandle GetFieldFor(int rowId)
	{
		return default;
	}

	internal int GetRowIdForFieldDefRow(int fieldDefRowId)
	{
		return 0;
	}
}
