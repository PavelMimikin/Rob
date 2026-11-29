using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ImplMapTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsModuleRefTableRowRefSizeSmall = false;

	private readonly bool _IsMemberForwardRowRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _MemberForwardedOffset = 0;

	private readonly int _ImportNameOffset = 0;

	private readonly int _ImportScopeOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ImplMapTableReader(int numberOfRows, bool declaredSorted, int moduleRefTableRowRefSize, int memberForwardedRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal MethodImport GetImport(int rowId)
	{
		return default;
	}

	internal EntityHandle GetMemberForwarded(int rowId)
	{
		return default;
	}

	internal int FindImplForMethod(MethodDefinitionHandle methodDef)
	{
		return 0;
	}

	private int BinarySearchTag(uint searchCodedTag)
	{
		return 0;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
