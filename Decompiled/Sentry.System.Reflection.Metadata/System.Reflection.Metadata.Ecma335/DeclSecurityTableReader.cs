using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct DeclSecurityTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsHasDeclSecurityRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _ActionOffset = 0;

	private readonly int _ParentOffset = 0;

	private readonly int _PermissionSetOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal DeclSecurityTableReader(int numberOfRows, bool declaredSorted, int hasDeclSecurityRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal DeclarativeSecurityAction GetAction(int rowId)
	{
		return DeclarativeSecurityAction.None;
	}

	internal EntityHandle GetParent(int rowId)
	{
		return default;
	}

	internal BlobHandle GetPermissionSet(int rowId)
	{
		return default;
	}

	internal void GetAttributeRange(EntityHandle parentToken, out int firstImplRowId, out int lastImplRowId)
	{
		firstImplRowId = default;
		lastImplRowId = default;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
