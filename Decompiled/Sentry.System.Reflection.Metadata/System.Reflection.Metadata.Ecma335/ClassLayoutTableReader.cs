using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal struct ClassLayoutTableReader
{
	internal int NumberOfRows = 0;

	private readonly bool _IsTypeDefTableRowRefSizeSmall = false;

	private readonly int _PackagingSizeOffset = 0;

	private readonly int _ClassSizeOffset = 0;

	private readonly int _ParentOffset = 0;

	internal readonly int RowSize = 0;

	internal MemoryBlock Block = default;

	internal ClassLayoutTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal TypeDefinitionHandle GetParent(int rowId)
	{
		return default;
	}

	internal ushort GetPackingSize(int rowId)
	{
		return 0;
	}

	internal uint GetClassSize(int rowId)
	{
		return 0u;
	}

	internal int FindRow(TypeDefinitionHandle typeDef)
	{
		return 0;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
