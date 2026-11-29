using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct TypeRefTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsResolutionScopeRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _ResolutionScopeOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _NamespaceOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal TypeRefTableReader(int numberOfRows, int resolutionScopeRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal EntityHandle GetResolutionScope(TypeReferenceHandle handle)
	{
		return default;
	}

	internal StringHandle GetName(TypeReferenceHandle handle)
	{
		return default;
	}

	internal StringHandle GetNamespace(TypeReferenceHandle handle)
	{
		return default;
	}
}
