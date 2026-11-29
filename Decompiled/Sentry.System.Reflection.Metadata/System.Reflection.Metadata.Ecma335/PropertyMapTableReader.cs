using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct PropertyMapTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsTypeDefTableRowRefSizeSmall = false;

	private readonly bool _IsPropertyRefSizeSmall = false;

	private readonly int _ParentOffset = 0;

	private readonly int _PropertyListOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal PropertyMapTableReader(int numberOfRows, int typeDefTableRowRefSize, int propertyRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal int FindPropertyMapRowIdFor(TypeDefinitionHandle typeDef)
	{
		return 0;
	}

	internal TypeDefinitionHandle GetParentType(int rowId)
	{
		return default;
	}

	internal int GetPropertyListStartFor(int rowId)
	{
		return 0;
	}
}
