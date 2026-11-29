using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct PropertyPtrTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsPropertyTableRowRefSizeSmall = false;

	private readonly int _PropertyOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal PropertyPtrTableReader(int numberOfRows, int propertyTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal PropertyDefinitionHandle GetPropertyFor(int rowId)
	{
		return default;
	}
}
