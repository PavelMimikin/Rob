using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct NestedClassTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsTypeDefTableRowRefSizeSmall = false;

	private readonly int _NestedClassOffset = 0;

	private readonly int _EnclosingClassOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal NestedClassTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal TypeDefinitionHandle GetNestedClass(int rowId)
	{
		return default;
	}

	internal TypeDefinitionHandle GetEnclosingClass(int rowId)
	{
		return default;
	}

	internal TypeDefinitionHandle FindEnclosingType(TypeDefinitionHandle nestedTypeDef)
	{
		return default;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
