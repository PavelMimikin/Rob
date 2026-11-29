using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct FieldRVATableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsFieldTableRowRefSizeSmall = false;

	private readonly int _RvaOffset = 0;

	private readonly int _FieldOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal FieldRVATableReader(int numberOfRows, bool declaredSorted, int fieldTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal int GetRva(int rowId)
	{
		return 0;
	}

	internal int FindFieldRvaRowId(int fieldDefRowId)
	{
		return 0;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
