using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct EventPtrTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsEventTableRowRefSizeSmall = false;

	private readonly int _EventOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal EventPtrTableReader(int numberOfRows, int eventTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal EventDefinitionHandle GetEventFor(int rowId)
	{
		return default;
	}
}
