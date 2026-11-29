using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct MethodImplTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsTypeDefTableRowRefSizeSmall = false;

	private readonly bool _IsMethodDefOrRefRefSizeSmall = false;

	private readonly int _ClassOffset = 0;

	private readonly int _MethodBodyOffset = 0;

	private readonly int _MethodDeclarationOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal MethodImplTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, int methodDefOrRefRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal TypeDefinitionHandle GetClass(MethodImplementationHandle handle)
	{
		return default;
	}

	internal EntityHandle GetMethodBody(MethodImplementationHandle handle)
	{
		return default;
	}

	internal EntityHandle GetMethodDeclaration(MethodImplementationHandle handle)
	{
		return default;
	}

	internal void GetMethodImplRange(TypeDefinitionHandle typeDef, out int firstImplRowId, out int lastImplRowId)
	{
		firstImplRowId = default;
		lastImplRowId = default;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
