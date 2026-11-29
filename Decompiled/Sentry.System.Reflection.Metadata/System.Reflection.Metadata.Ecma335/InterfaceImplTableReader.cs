using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct InterfaceImplTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsTypeDefTableRowRefSizeSmall = false;

	private readonly bool _IsTypeDefOrRefRefSizeSmall = false;

	private readonly int _ClassOffset = 0;

	private readonly int _InterfaceOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal InterfaceImplTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, int typeDefOrRefRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	private bool CheckSorted()
	{
		return false;
	}

	internal void GetInterfaceImplRange(TypeDefinitionHandle typeDef, out int firstImplRowId, out int lastImplRowId)
	{
		firstImplRowId = default;
		lastImplRowId = default;
	}

	internal EntityHandle GetInterface(int rowId)
	{
		return default;
	}
}
