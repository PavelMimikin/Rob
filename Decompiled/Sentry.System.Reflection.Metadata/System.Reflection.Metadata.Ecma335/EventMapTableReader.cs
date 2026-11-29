using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct EventMapTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsTypeDefTableRowRefSizeSmall = false;

	private readonly bool _IsEventRefSizeSmall = false;

	private readonly int _ParentOffset = 0;

	private readonly int _EventListOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal EventMapTableReader(int numberOfRows, int typeDefTableRowRefSize, int eventRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal int FindEventMapRowIdFor(TypeDefinitionHandle typeDef)
	{
		return 0;
	}

	internal TypeDefinitionHandle GetParentType(int rowId)
	{
		return default;
	}

	internal int GetEventListStartFor(int rowId)
	{
		return 0;
	}
}
