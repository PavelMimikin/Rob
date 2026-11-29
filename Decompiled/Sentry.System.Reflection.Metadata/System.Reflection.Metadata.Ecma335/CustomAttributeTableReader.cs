using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct CustomAttributeTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsHasCustomAttributeRefSizeSmall = false;

	private readonly bool _IsCustomAttributeTypeRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _ParentOffset = 0;

	private readonly int _TypeOffset = 0;

	private readonly int _ValueOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal readonly int[]? PtrTable = null;

	internal CustomAttributeTableReader(int numberOfRows, bool declaredSorted, int hasCustomAttributeRefSize, int customAttributeTypeRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal EntityHandle GetParent(CustomAttributeHandle handle)
	{
		return default;
	}

	internal EntityHandle GetConstructor(CustomAttributeHandle handle)
	{
		return default;
	}

	internal BlobHandle GetValue(CustomAttributeHandle handle)
	{
		return default;
	}

	internal void GetAttributeRange(EntityHandle parentHandle, out int firstImplRowId, out int lastImplRowId)
	{
		firstImplRowId = default;
		lastImplRowId = default;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
